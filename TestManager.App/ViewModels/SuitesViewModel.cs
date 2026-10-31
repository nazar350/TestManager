using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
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

    public ObservableCollection<TreeNodeResponse> Roots { get; } = new();
    public ObservableCollection<SelectableRequirement> Requirements { get; } = new();

    [ObservableProperty] private TreeNodeResponse? selectedNode;

    [ObservableProperty] private string newSuiteName = string.Empty;
    [ObservableProperty] private string newSuiteDescription = string.Empty;

    [ObservableProperty] private string newCaseTitle = string.Empty;
    [ObservableProperty] private string newCaseSteps = string.Empty;
    [ObservableProperty] private string newCaseExpected = string.Empty;

    [ObservableProperty] private string statusMessage = string.Empty;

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

            await ReloadTreeAsync();
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private async Task ReloadTreeAsync()
    {
        var suites = await api.GetSuitesAsync();
        Roots.Clear();

        foreach (var root in suites.Where(s => s.ParentSuiteId is null))
        {
            var tree = await api.GetTreeAsync(root.Id);
            if (tree is not null)
                Roots.Add(tree);
        }

        StatusMessage = $"Кореневих сьютів: {Roots.Count}";
    }

    [RelayCommand]
    private async Task AddRootSuiteAsync() => await CreateSuiteAsync(null);

    [RelayCommand]
    private async Task AddChildSuiteAsync()
    {
        if (SelectedNode is not { Type: "suite" } parent)
        {
            StatusMessage = "Оберіть у дереві сьют, до якого додати підсьют";
            return;
        }

        await CreateSuiteAsync(parent.Id);
    }

    private async Task CreateSuiteAsync(Guid? parentId)
    {
        if (string.IsNullOrWhiteSpace(NewSuiteName))
        {
            StatusMessage = "Введіть назву сьюта";
            return;
        }

        try
        {
            await api.CreateSuiteAsync(NewSuiteName.Trim(), NewSuiteDescription.Trim(), parentId);
            NewSuiteName = string.Empty;
            NewSuiteDescription = string.Empty;
            await ReloadTreeAsync();
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    [RelayCommand]
    private async Task AddCaseAsync()
    {
        if (SelectedNode is not { Type: "suite" } suite)
        {
            StatusMessage = "Оберіть у дереві сьют, до якого додати кейс";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewCaseTitle))
        {
            StatusMessage = "Введіть назву кейса";
            return;
        }

        var requirementIds = Requirements
            .Where(r => r.IsSelected)
            .Select(r => r.Requirement.Id)
            .ToList();

        try
        {
            await api.CreateCaseAsync(new CreateCaseRequest(
                suite.Id,
                NewCaseTitle.Trim(),
                NewCaseSteps.Trim(),
                NewCaseExpected.Trim(),
                requirementIds));

            NewCaseTitle = string.Empty;
            NewCaseSteps = string.Empty;
            NewCaseExpected = string.Empty;
            foreach (var requirement in Requirements)
                requirement.IsSelected = false;

            await ReloadTreeAsync();
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }
}