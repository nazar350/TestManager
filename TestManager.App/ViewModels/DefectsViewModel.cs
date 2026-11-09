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

public partial class DefectsViewModel : ViewModelBase
{
    private readonly ApiClient api;
    private List<UserResponse> users = new();
    private Guid? selectedDefectId;

    public ObservableCollection<TileViewModel> DefectTiles { get; } = new();
    public ObservableCollection<UserResponse> Developers { get; } = new();
    public string[] FilterOptions { get; } = { "Усі", "Нові", "В роботі", "Виправлені", "Верифіковані" };

    [ObservableProperty] private string selectedFilter = "Усі";
    [ObservableProperty] private UserResponse? selectedDeveloper;

    [ObservableProperty] private bool isShowingDetails;
    [ObservableProperty] private string detailTitle = string.Empty;
    [ObservableProperty] private string detailDescription = string.Empty;
    [ObservableProperty] private string detailInfo = string.Empty;
    [ObservableProperty] private string detailAttachments = string.Empty;

    [ObservableProperty] private string statusMessage = string.Empty;

    public DefectsViewModel(ApiClient api)
    {
        this.api = api;
        _ = LoadAsync();
    }

    // Зміна фільтра одразу перезавантажує список
    partial void OnSelectedFilterChanged(string value) => _ = LoadAsync();

    private static string Describe(HttpRequestException ex) =>
        ex.StatusCode is null ? "Не вдалося підключитися до Api. Чи запущений він?" : ex.Message;

    private static string StatusLabel(string status) => status switch
    {
        "New" => "Новий",
        "InProgress" => "В роботі",
        "Fixed" => "Виправлено",
        "Verified" => "Верифіковано",
        _ => status
    };

    private static string AttachmentLabel(string type) => type switch
    {
        "Screenshot" => "Скріншот",
        "Log" => "Лог",
        "Coordinates" => "Координати",
        _ => type
    };

    private static string? FilterToStatus(string filter) => filter switch
    {
        "Нові" => "New",
        "В роботі" => "InProgress",
        "Виправлені" => "Fixed",
        "Верифіковані" => "Verified",
        _ => null
    };

    // Забарвлення плитки: використовуємо вже наявні кольори статусів результатів
    private static string ColorKey(string status) => status switch
    {
        "New" => "Failed",
        "InProgress" => "Blocked",
        "Verified" => "Passed",
        _ => string.Empty
    };

    private string UserName(Guid? id) =>
        id is null ? "не призначено" : users.FirstOrDefault(u => u.Id == id)?.Name ?? "невідомий";

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            users = await api.GetUsersAsync();
            Developers.Clear();
            foreach (var user in users.Where(u => u.Role == "Developer"))
                Developers.Add(user);

            var defects = await api.GetDefectsAsync(FilterToStatus(SelectedFilter));

            DefectTiles.Clear();
            foreach (var defect in defects)
            {
                var subtitle =
                    $"{defect.Severity} · {StatusLabel(defect.Status)}{Environment.NewLine}" +
                    UserName(defect.AssignedDeveloperId);

                DefectTiles.Add(new TileViewModel(defect.Title, subtitle, false, true,
                    () => _ = ShowDetailsAsync(defect.Id))
                { Status = ColorKey(defect.Status) });
            }

            StatusMessage = $"Дефектів: {defects.Count}";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private async Task ShowDetailsAsync(Guid id)
    {
        try
        {
            var defect = await api.GetDefectAsync(id);
            if (defect is null)
                return;

            selectedDefectId = id;
            DetailTitle = defect.Title;
            DetailDescription = defect.Description;
            var author = defect.ReportedByUserId is null ? "невідомий" : UserName(defect.ReportedByUserId);
            DetailInfo =
                $"Критичність: {defect.Severity}  ·  Стан: {StatusLabel(defect.Status)}  ·  " +
                $"Виконавець: {UserName(defect.AssignedDeveloperId)}  ·  Автор: {author}";
            DetailAttachments = defect.Attachments.Count == 0
                ? "Вкладень немає"
                : string.Join(Environment.NewLine,
                    defect.Attachments
                        .OrderBy(a => a.Type)
                        .Select(a => $"• {AttachmentLabel(a.Type)}: {a.Data}"));

            SelectedDeveloper = null;
            IsShowingDetails = true;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    [RelayCommand]
    private void CloseDetails() => IsShowingDetails = false;

    [RelayCommand]
    private Task MarkInProgressAsync() => ChangeStatusAsync("InProgress");

    [RelayCommand]
    private Task MarkFixedAsync() => ChangeStatusAsync("Fixed");

    [RelayCommand]
    private Task VerifyAsync() => ChangeStatusAsync("Verified");

    [RelayCommand]
    private Task ReopenAsync() => ChangeStatusAsync("Reopen");

    private async Task ChangeStatusAsync(string action)
    {
        if (selectedDefectId is not Guid id)
            return;

        try
        {
            await api.SetDefectStatusAsync(id, action);
            await LoadAsync();
            await ShowDetailsAsync(id);
            StatusMessage = "Стан змінено";
        }
        catch (HttpRequestException ex)
        {
            // Наприклад, 409 від State: перехід недозволений
            StatusMessage = Describe(ex);
        }
    }

    [RelayCommand]
    private async Task AssignDeveloperAsync()
    {
        if (selectedDefectId is not Guid id)
            return;

        if (SelectedDeveloper is null)
        {
            StatusMessage = "Оберіть розробника";
            return;
        }

        try
        {
            await api.AssignDeveloperAsync(id, SelectedDeveloper.Id);
            await LoadAsync();
            await ShowDetailsAsync(id);
            StatusMessage = "Розробника призначено";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    [RelayCommand]
    private async Task UndoAsync()
    {
        try
        {
            var undone = await api.UndoAsync();
            await LoadAsync();

            if (IsShowingDetails && selectedDefectId is Guid id)
                await ShowDetailsAsync(id);

            StatusMessage = $"Скасовано останню дію ({undone})";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }
}