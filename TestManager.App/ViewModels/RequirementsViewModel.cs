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

public partial class RequirementsViewModel : ViewModelBase
{
    private readonly ApiClient api;

    public ObservableCollection<TileViewModel> Tiles { get; } = new();

    [ObservableProperty] private bool isAdding;
    [ObservableProperty] private string formTitle = "Нова вимога";
    [ObservableProperty] private string newTitle = string.Empty;
    [ObservableProperty] private string newDescription = string.Empty;

    [ObservableProperty] private bool isShowingDetails;
    [ObservableProperty] private string detailTitle = string.Empty;
    [ObservableProperty] private string detailDescription = string.Empty;
    [ObservableProperty] private string detailCases = string.Empty;

    [ObservableProperty] private string statusMessage = string.Empty;

    [ObservableProperty] private bool isConfirmingDelete;
    [ObservableProperty] private string deleteConfirmText = string.Empty;

    private RequirementResponse? selectedRequirement;
    private Func<Task>? pendingDelete;
    private Guid? editingId;

    public RequirementsViewModel(ApiClient api)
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
            var items = await api.GetRequirementsAsync();

            Tiles.Clear();
            foreach (var item in items)
            {
                Tiles.Add(new TileViewModel(
                    item.Title, item.Description, false, true,
                    () => _ = ShowDetailsAsync(item)));
            }

            Tiles.Add(new TileViewModel("+", "Додати вимогу", true, true, ShowAddForm));
            StatusMessage = $"Вимог: {items.Count}";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private async Task ShowDetailsAsync(RequirementResponse requirement)
    {
        try
        {
            var rows = await api.GetTraceabilityAsync();
            var cases = rows
                .Where(r => r.RequirementId == requirement.Id && r.TestCaseId is not null)
                .Select(r => $"• {r.TestCaseTitle} (останній результат: {r.LastStatus ?? "ще не виконувався"})")
                .ToList();

            IsAdding = false;
            DetailTitle = requirement.Title;
            DetailDescription = requirement.Description;
            DetailCases = cases.Count == 0
                ? "Жоден кейс поки не перевіряє цю вимогу"
                : string.Join(Environment.NewLine, cases);
            selectedRequirement = requirement;
            IsShowingDetails = true;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private void ShowAddForm()
    {
        editingId = null;
        FormTitle = "Нова вимога";
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        IsShowingDetails = false;
        IsAdding = true;
        StatusMessage = string.Empty;
    }

    [RelayCommand]
    private void CancelForm()
    {
        editingId = null;
        IsAdding = false;
        IsShowingDetails = false;
    }

    [RelayCommand]
    private async Task CreateRequirementAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            StatusMessage = "Введіть назву вимоги";
            return;
        }

        var wasEditing = editingId is not null;

        try
        {
            if (editingId is Guid id)
                await api.UpdateRequirementAsync(id, NewTitle.Trim(), NewDescription.Trim());
            else
                await api.CreateRequirementAsync(NewTitle.Trim(), NewDescription.Trim());

            editingId = null;
            NewTitle = string.Empty;
            NewDescription = string.Empty;
            IsAdding = false;

            await LoadAsync();
            StatusMessage = wasEditing ? "Зміни збережено" : "Вимогу створено";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }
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
    private void DeleteRequirement()
    {
        if (selectedRequirement is null)
            return;

        var requirement = selectedRequirement;
        AskDelete($"Видалити вимогу «{requirement.Title}»? Зв'язки з кейсами буде прибрано.", async () =>
        {
            try
            {
                await api.DeleteRequirementAsync(requirement.Id);
                IsShowingDetails = false;
                await LoadAsync();
                StatusMessage = "Вимогу видалено";
            }
            catch (HttpRequestException ex)
            {
                StatusMessage = Describe(ex);
            }
        });
    }

    [RelayCommand]
    private void EditRequirement()
    {
        if (selectedRequirement is null)
            return;

        editingId = selectedRequirement.Id;
        FormTitle = "Редагування вимоги";
        NewTitle = selectedRequirement.Title;
        NewDescription = selectedRequirement.Description;
        IsShowingDetails = false;
        IsAdding = true;
    }
}