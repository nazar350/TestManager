using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TestManager.App.Models;
using TestManager.App.Services;

namespace TestManager.App.ViewModels;

public partial class SelectableRequirement : ObservableObject
{
    public RequirementResponse Requirement { get; }
    public string Display => $"{Requirement.Title} — {Requirement.Description}";

    [ObservableProperty] private bool isSelected;

    public SelectableRequirement(RequirementResponse requirement)
    {
        Requirement = requirement;
    }
}

public partial class SuitesViewModel : ViewModelBase
{
    private readonly ApiClient api;
    private List<SuiteResponse> allSuites = new();

    public ObservableCollection<TileViewModel> SuiteTiles { get; } = new();
    public ObservableCollection<TileViewModel> CaseTiles { get; } = new();
    public ObservableCollection<SelectableRequirement> Requirements { get; } = new();

    [ObservableProperty] private SuiteResponse? currentSuite;
    [ObservableProperty] private bool isInsideSuite;
    [ObservableProperty] private string breadcrumb = "Усі сьюти";
    [ObservableProperty] private string suitesHeader = "Сьюти";
    [ObservableProperty] private string suiteFormTitle = "Новий сьют";
    [ObservableProperty] private string caseFormTitle = "Новий кейс";


    [ObservableProperty] private bool isAddingSuite;
    [ObservableProperty] private bool isAddingCase;

    [ObservableProperty] private string newSuiteName = string.Empty;
    [ObservableProperty] private string newSuiteDescription = string.Empty;

    [ObservableProperty] private string newCaseTitle = string.Empty;
    [ObservableProperty] private string newCaseSteps = string.Empty;
    [ObservableProperty] private string newCaseExpected = string.Empty;

    [ObservableProperty] private string statusMessage = string.Empty;

    [ObservableProperty] private bool isConfirmingDelete;
    [ObservableProperty] private string deleteConfirmText = string.Empty;

    [ObservableProperty] private bool isShowingCaseDetails;
    [ObservableProperty] private string caseDetailTitle = string.Empty;
    [ObservableProperty] private string caseDetailSteps = string.Empty;
    [ObservableProperty] private string caseDetailExpected = string.Empty;
    [ObservableProperty] private string caseDetailRequirements = string.Empty;

    private Guid? selectedCaseId;
    private Func<Task>? pendingDelete;
    private Guid? editingSuiteId;
    private Guid? editingCaseId;
    private HashSet<Guid> selectedCaseRequirementIds = new();


    public SuitesViewModel(ApiClient api)
    {
        this.api = api;
        _ = LoadAsync();
    }

    private static string Describe(HttpRequestException ex) =>
        ex.StatusCode is null ? "Не вдалося підключитися до Api. Чи запущений він?" : ex.Message;

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var requirements = await api.GetRequirementsAsync();
            Requirements.Clear();
            foreach (var requirement in requirements)
                Requirements.Add(new SelectableRequirement(requirement));

            await RefreshAsync();
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    // Перезавантажує сьюти з Api і перебудовує поточний екран
    private async Task RefreshAsync()
    {
        allSuites = await api.GetSuitesAsync();

        if (CurrentSuite is not null)
            CurrentSuite = allSuites.FirstOrDefault(s => s.Id == CurrentSuite.Id);

        UpdateHeader();
        BuildSuiteTiles();
        await BuildCaseTilesAsync();
    }

    private void UpdateHeader()
    {
        IsInsideSuite = CurrentSuite is not null;
        SuitesHeader = CurrentSuite is null ? "Сьюти" : "Підсьюти";

        var names = new List<string>();
        var current = CurrentSuite;
        while (current is not null)
        {
            names.Insert(0, current.Name);
            var parentId = current.ParentSuiteId;
            current = allSuites.FirstOrDefault(s => s.Id == parentId);
        }

        Breadcrumb = string.Join("  ›  ", new[] { "Усі сьюти" }.Concat(names));
    }

    private void BuildSuiteTiles()
    {
        SuiteTiles.Clear();

        var parentId = CurrentSuite?.Id;
        foreach (var suite in allSuites.Where(s => s.ParentSuiteId == parentId))
        {
            SuiteTiles.Add(new TileViewModel(
                suite.Name, suite.Description, false, true,
                () => _ = OpenSuiteAsync(suite)));
        }

        SuiteTiles.Add(new TileViewModel("+", "Додати сьют", true, true, ShowAddSuiteForm));
    }

    private async Task BuildCaseTilesAsync()
    {
        CaseTiles.Clear();
        if (CurrentSuite is null)
            return;

        var tree = await api.GetTreeAsync(CurrentSuite.Id);
        var cases = tree?.Children.Where(c => c.Type == "case")
                    ?? Enumerable.Empty<TreeNodeResponse>();

        foreach (var testCase in cases)
        {
            var caseId = testCase.Id;
            CaseTiles.Add(new TileViewModel(
                testCase.Name, string.Empty, false, true,
                () => _ = ShowCaseDetailsAsync(caseId)));
        }

        CaseTiles.Add(new TileViewModel("+", "Додати кейс", true, true, ShowAddCaseForm));
    }

    private async Task OpenSuiteAsync(SuiteResponse suite)
    {
        try
        {
            CurrentSuite = suite;
            HideForms();
            UpdateHeader();
            BuildSuiteTiles();
            await BuildCaseTilesAsync();
            StatusMessage = string.Empty;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        if (CurrentSuite is null)
            return;

        var parentId = CurrentSuite.ParentSuiteId;
        CurrentSuite = allSuites.FirstOrDefault(s => s.Id == parentId);

        HideForms();
        UpdateHeader();
        BuildSuiteTiles();

        try
        {
            await BuildCaseTilesAsync();
            StatusMessage = string.Empty;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private void ShowAddSuiteForm()
    {
        HideForms();
        SuiteFormTitle = "Новий сьют";
        NewSuiteName = string.Empty;
        NewSuiteDescription = string.Empty;
        IsAddingSuite = true;
        StatusMessage = string.Empty;
    }

    private void ShowAddCaseForm()
    {
        HideForms();
        CaseFormTitle = "Новий кейс";
        NewCaseTitle = string.Empty;
        NewCaseSteps = string.Empty;
        NewCaseExpected = string.Empty;
        foreach (var requirement in Requirements)
            requirement.IsSelected = false;
        IsAddingCase = true;
        StatusMessage = string.Empty;
    }

    private void HideForms()
    {
        IsAddingSuite = false;
        IsAddingCase = false;
        IsShowingCaseDetails = false;
        editingSuiteId = null;
        editingCaseId = null;
    }

    [RelayCommand]
    private void CancelForm() => HideForms();

    [RelayCommand]
    private async Task CreateSuiteAsync()
    {
        if (string.IsNullOrWhiteSpace(NewSuiteName))
        {
            StatusMessage = "Введіть назву сьюта";
            return;
        }

        var editId = editingSuiteId;

        try
        {
            if (editId is Guid id)
                await api.UpdateSuiteAsync(id, NewSuiteName.Trim(), NewSuiteDescription.Trim());
            else
                await api.CreateSuiteAsync(NewSuiteName.Trim(), NewSuiteDescription.Trim(), CurrentSuite?.Id);

            NewSuiteName = string.Empty;
            NewSuiteDescription = string.Empty;
            HideForms();

            await RefreshAsync();
            StatusMessage = editId is null ? "Сьют створено" : "Зміни збережено";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    [RelayCommand]
    private async Task CreateCaseAsync()
    {
        if (CurrentSuite is null)
            return;

        if (string.IsNullOrWhiteSpace(NewCaseTitle))
        {
            StatusMessage = "Введіть назву кейса";
            return;
        }

        var requirementIds = Requirements
            .Where(r => r.IsSelected)
            .Select(r => r.Requirement.Id)
            .ToList();

        var editId = editingCaseId;

        try
        {
            if (editId is Guid id)
            {
                await api.UpdateCaseAsync(id, new UpdateCaseRequest(
                    NewCaseTitle.Trim(), NewCaseSteps.Trim(), NewCaseExpected.Trim(), requirementIds));
            }
            else
            {
                await api.CreateCaseAsync(new CreateCaseRequest(
                    CurrentSuite.Id, NewCaseTitle.Trim(), NewCaseSteps.Trim(),
                    NewCaseExpected.Trim(), requirementIds));
            }

            NewCaseTitle = string.Empty;
            NewCaseSteps = string.Empty;
            NewCaseExpected = string.Empty;
            foreach (var requirement in Requirements)
                requirement.IsSelected = false;
            HideForms();

            await RefreshAsync();
            StatusMessage = editId is null ? "Кейс створено" : "Зміни збережено";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private async Task ShowCaseDetailsAsync(Guid caseId)
    {
        try
        {
            var testCase = await api.GetCaseAsync(caseId);
            if (testCase is null)
                return;

            HideForms();
            selectedCaseId = caseId;
            selectedCaseRequirementIds = testCase.Requirements.Select(r => r.Id).ToHashSet();
            CaseDetailTitle = testCase.Title;
            CaseDetailSteps = testCase.Steps;
            CaseDetailExpected = testCase.ExpectedResult;
            CaseDetailRequirements = testCase.Requirements.Count == 0
                ? "Кейс не прив'язано до жодної вимоги"
                : string.Join(Environment.NewLine,
                    testCase.Requirements.Select(r => $"• {r.Title} — {r.Description}"));
            IsShowingCaseDetails = true;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    [RelayCommand]
    private void EditCurrentSuite()
    {
        if (CurrentSuite is null)
            return;

        HideForms();
        editingSuiteId = CurrentSuite.Id;
        SuiteFormTitle = "Редагування сьюта";
        NewSuiteName = CurrentSuite.Name;
        NewSuiteDescription = CurrentSuite.Description;
        IsAddingSuite = true;
    }

    [RelayCommand]
    private void EditSelectedCase()
    {
        if (selectedCaseId is not Guid caseId)
            return;

        var title = CaseDetailTitle;
        var steps = CaseDetailSteps;
        var expected = CaseDetailExpected;

        HideForms();
        editingCaseId = caseId;
        CaseFormTitle = "Редагування кейса";
        NewCaseTitle = title;
        NewCaseSteps = steps;
        NewCaseExpected = expected;
        foreach (var requirement in Requirements)
            requirement.IsSelected = selectedCaseRequirementIds.Contains(requirement.Requirement.Id);
        IsAddingCase = true;
    }

    [RelayCommand]
    private void CloseDetails() => IsShowingCaseDetails = false;

    private void AskDelete(string text, Func<Task> action)
    {
        pendingDelete = action;
        DeleteConfirmText = text;
        IsConfirmingDelete = true;
    }

    [RelayCommand]
    private async Task ConfirmDeleteAsync()
    {
        var action = pendingDelete;
        pendingDelete = null;
        IsConfirmingDelete = false;

        if (action is not null)
            await action();
    }

    [RelayCommand]
    private void CancelDelete()
    {
        pendingDelete = null;
        IsConfirmingDelete = false;
    }

    [RelayCommand]
    private void DeleteCurrentSuite()
    {
        if (CurrentSuite is null)
            return;

        var suite = CurrentSuite;
        AskDelete($"Видалити сьют «{suite.Name}» разом з підсьютами й кейсами?", async () =>
        {
            try
            {
                await api.DeleteSuiteAsync(suite.Id);

                allSuites = await api.GetSuitesAsync();
                CurrentSuite = allSuites.FirstOrDefault(s => s.Id == suite.ParentSuiteId);

                HideForms();
                UpdateHeader();
                BuildSuiteTiles();
                await BuildCaseTilesAsync();
                StatusMessage = "Сьют видалено";
            }
            catch (HttpRequestException ex)
            {
                StatusMessage = Describe(ex);
            }
        });
    }

    [RelayCommand]
    private void DeleteSelectedCase()
    {
        if (selectedCaseId is not Guid caseId)
            return;

        AskDelete($"Видалити кейс «{CaseDetailTitle}»?", async () =>
        {
            try
            {
                await api.DeleteCaseAsync(caseId);
                HideForms();
                await RefreshAsync();
                StatusMessage = "Кейс видалено";
            }
            catch (HttpRequestException ex)
            {
                StatusMessage = Describe(ex);
            }
        });
    }
}