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

public partial class SelectableCase : ObservableObject
{
    public Guid CaseId { get; }
    public string Display { get; }

    [ObservableProperty] private bool isSelected;

    public SelectableCase(Guid caseId, string display)
    {
        CaseId = caseId;
        Display = display;
    }
}

public partial class RunsViewModel : ViewModelBase
{
    private readonly ApiClient api;
    private List<ResultResponse> currentResults = new();
    private ResultResponse? selectedResult;
    private List<UserResponse> users = new();

    public ObservableCollection<TileViewModel> RunTiles { get; } = new();
    public ObservableCollection<TileViewModel> ResultTiles { get; } = new();
    public ObservableCollection<SelectableCase> CaseChoices { get; } = new();
    public ObservableCollection<UserResponse> Testers { get; } = new();

    public string[] SeverityOptions { get; } = { "Low", "Medium", "High", "Critical" };

    [ObservableProperty] private RunResponse? currentRun;
    [ObservableProperty] private bool isInsideRun;
    [ObservableProperty] private string breadcrumb = "Усі прогони";

    [ObservableProperty] private bool isAddingRun;
    [ObservableProperty] private string newRunName = string.Empty;
    [ObservableProperty] private string newRunBuild = string.Empty;

    [ObservableProperty] private bool isShowingResultDetails;
    [ObservableProperty] private string resultCaseTitle = string.Empty;
    [ObservableProperty] private string resultStatusText = string.Empty;
    [ObservableProperty] private string resultSteps = string.Empty;
    [ObservableProperty] private string resultExpected = string.Empty;

    [ObservableProperty] private bool isReportingBug;
    [ObservableProperty] private string bugTitle = string.Empty;
    [ObservableProperty] private string bugDescription = string.Empty;
    [ObservableProperty] private string selectedSeverity = "Medium";
    [ObservableProperty] private string bugScreenshotPath = string.Empty;
    [ObservableProperty] private string bugLogPath = string.Empty;
    [ObservableProperty] private string bugCoordinates = string.Empty;

    [ObservableProperty] private string statusMessage = string.Empty;
    [ObservableProperty] private UserResponse? selectedTester;

    public RunsViewModel(ApiClient api)
    {
        this.api = api;
        _ = LoadAsync();
    }

    private static string Describe(HttpRequestException ex) =>
        ex.StatusCode is null ? "Не вдалося підключитися до Api. Чи запущений він?" : ex.Message;

    private static string StatusLabel(string status) => status switch
    {
        "Untested" => "Не виконано",
        "Passed" => "Пройдено",
        "Failed" => "Провалено",
        "Blocked" => "Заблоковано",
        _ => status
    };

    // Api віддає час у UTC без позначки, тому позначаємо вручну
    private static DateTime ToLocal(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime();

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            users = await api.GetUsersAsync();
            Testers.Clear();
            foreach (var user in users.Where(u => u.Role == "Tester"))
                Testers.Add(user);
            var runs = await api.GetRunsAsync();
            BuildRunTiles(runs);

            if (CurrentRun is not null)
                await ReloadResultsAsync();

            StatusMessage = $"Прогонів: {runs.Count}";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private void BuildRunTiles(List<RunResponse> runs)
    {
        RunTiles.Clear();

        foreach (var run in runs.OrderByDescending(r => r.CreatedAt))
        {
            var tester = users.FirstOrDefault(u => u.Id == run.AssignedTesterId)?.Name ?? "без тестувальника";
            var subtitle =
                $"Білд {run.BuildVersion} · {tester}{Environment.NewLine}{ToLocal(run.CreatedAt):dd.MM.yyyy HH:mm}";

            RunTiles.Add(new TileViewModel(run.Name, subtitle, false, true,
                () => _ = OpenRunAsync(run)));
        }

        RunTiles.Add(new TileViewModel("+", "Новий прогін", true, true,
            () => _ = ShowAddRunFormAsync()));
    }

    private async Task OpenRunAsync(RunResponse run)
    {
        try
        {
            CurrentRun = run;
            IsInsideRun = true;
            IsAddingRun = false;
            IsShowingResultDetails = false;
            Breadcrumb = $"Усі прогони  ›  {run.Name} (білд {run.BuildVersion})";

            await ReloadResultsAsync();
            StatusMessage = string.Empty;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private async Task ReloadResultsAsync()
    {
        if (CurrentRun is null)
            return;

        currentResults = await api.GetRunResultsAsync(CurrentRun.Id);

        ResultTiles.Clear();
        foreach (var result in currentResults)
        {
            var subtitle = StatusLabel(result.Status);
            if (result.DefectsCount > 0)
                subtitle += $" · дефектів: {result.DefectsCount}";

            ResultTiles.Add(new TileViewModel(result.CaseTitle, subtitle, false, true,
                () => _ = ShowResultDetailsAsync(result))
            { Status = result.Status });
        }
    }

    [RelayCommand]
    private void GoBack()
    {
        CurrentRun = null;
        IsInsideRun = false;
        IsShowingResultDetails = false;
        Breadcrumb = "Усі прогони";
        ResultTiles.Clear();
        StatusMessage = string.Empty;
    }

    private async Task ShowResultDetailsAsync(ResultResponse result)
    {
        try
        {
            var testCase = await api.GetCaseAsync(result.TestCaseId);

            selectedResult = result;
            ResultCaseTitle = result.CaseTitle;
            ResultStatusText = StatusLabel(result.Status);
            ResultSteps = testCase?.Steps ?? string.Empty;
            ResultExpected = testCase?.ExpectedResult ?? string.Empty;

            IsAddingRun = false;
            IsReportingBug = false;
            IsShowingResultDetails = true;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    [RelayCommand]
    private void CloseResultDetails()
    {
        IsShowingResultDetails = false;
        IsReportingBug = false;
    }

    [RelayCommand]
    private async Task MarkPassedAsync() => await SetStatusAsync("Passed");

    [RelayCommand]
    private async Task MarkBlockedAsync()
    {
        // Заблокований кейс зазвичай блокує дефект, тому одразу пропонуємо баг-репорт
        if (await SetStatusAsync("Blocked"))
            OpenBugForm("Critical");
    }

    private async Task<bool> SetStatusAsync(string status)
    {
        if (selectedResult is null)
            return false;

        IsReportingBug = false;   // вибір іншого статусу закриває форму баг-репорту

        try
        {
            var id = selectedResult.Id;
            await api.SetResultStatusAsync(id, status);
            await ReloadResultsAsync();

            var updated = currentResults.FirstOrDefault(r => r.Id == id);
            if (updated is not null)
            {
                selectedResult = updated;
                ResultStatusText = StatusLabel(updated.Status);
            }

            StatusMessage = $"Збережено: {StatusLabel(status)}";
            return true;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
            return false;
        }
    }

    [RelayCommand]
    private async Task UndoAsync()
    {
        try
        {
            var undone = await api.UndoAsync();
            IsShowingResultDetails = false;
            await ReloadResultsAsync();
            StatusMessage = $"Скасовано останню дію ({undone})";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private async Task ShowAddRunFormAsync()
    {
        try
        {
            await LoadCaseChoicesAsync();
            IsShowingResultDetails = false;
            IsAddingRun = true;
            StatusMessage = string.Empty;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private async Task LoadCaseChoicesAsync()
    {
        var suites = await api.GetSuitesAsync();
        var choices = new List<SelectableCase>();

        foreach (var root in suites.Where(s => s.ParentSuiteId is null))
        {
            var tree = await api.GetTreeAsync(root.Id);
            if (tree is not null)
                CollectCases(tree, tree.Name, choices);
        }

        CaseChoices.Clear();
        foreach (var choice in choices)
            CaseChoices.Add(choice);
    }

    // Рекурсивно обходить дерево сьютів і збирає всі кейси зі шляхом
    private static void CollectCases(TreeNodeResponse node, string path, List<SelectableCase> result)
    {
        foreach (var child in node.Children)
        {
            if (child.Type == "case")
                result.Add(new SelectableCase(child.Id, $"{path}  ›  {child.Name}"));
            else
                CollectCases(child, $"{path}  ›  {child.Name}", result);
        }
    }

    [RelayCommand]
    private void CancelRunForm() => IsAddingRun = false;

    [RelayCommand]
    private async Task CreateRunAsync()
    {
        if (string.IsNullOrWhiteSpace(NewRunName) || string.IsNullOrWhiteSpace(NewRunBuild))
        {
            StatusMessage = "Введіть назву прогону та версію білда";
            return;
        }

        var caseIds = CaseChoices.Where(c => c.IsSelected).Select(c => c.CaseId).ToList();
        if (caseIds.Count == 0)
        {
            StatusMessage = "Оберіть хоча б один кейс";
            return;
        }

        try
        {
            await api.CreateRunAsync(new CreateRunRequest(
                NewRunName.Trim(), NewRunBuild.Trim(), SelectedTester?.Id, caseIds));

            NewRunName = string.Empty;
            NewRunBuild = string.Empty;
            SelectedTester = null;
            IsAddingRun = false;

            await LoadAsync();
            StatusMessage = "Прогін створено";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }  

    [RelayCommand]
    private void StartBugReport() => OpenBugForm("Medium");

    private void OpenBugForm(string severity)
    {
        if (selectedResult is null)
            return;

        // Форма заповнюється даними кейса, щоб тестувальник не друкував їх удруге
        BugTitle = ResultCaseTitle;
        BugDescription =
            $"Кроки:{Environment.NewLine}{ResultSteps}{Environment.NewLine}{Environment.NewLine}" +
            $"Очікувалось: {ResultExpected}{Environment.NewLine}{Environment.NewLine}" +
            "Фактично: ";
        SelectedSeverity = severity;
        BugScreenshotPath = string.Empty;
        BugLogPath = string.Empty;
        BugCoordinates = string.Empty;

        IsReportingBug = true;
    }

    [RelayCommand]
    private void CancelBugReport() => IsReportingBug = false;

    [RelayCommand]
    private async Task SubmitBugReportAsync()
    {
        if (selectedResult is null)
            return;

        if (string.IsNullOrWhiteSpace(BugTitle))
        {
            StatusMessage = "Введіть назву дефекту";
            return;
        }

        try
        {
            var request = new CreateDefectRequest(
                BugTitle.Trim(),
                BugDescription.Trim(),
                SelectedSeverity,
                string.IsNullOrWhiteSpace(BugScreenshotPath) ? null : new List<string> { BugScreenshotPath.Trim() },
                string.IsNullOrWhiteSpace(BugLogPath) ? null : new List<string> { BugLogPath.Trim() },
                string.IsNullOrWhiteSpace(BugCoordinates) ? null : BugCoordinates.Trim(),
                CurrentRun?.AssignedTesterId);

            await api.CreateDefectAsync(selectedResult.Id, request);

            IsReportingBug = false;
            IsShowingResultDetails = false;
            await ReloadResultsAsync();
            StatusMessage = "Дефект створено";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }
}