using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Threading.Tasks;
using TestManager.App.Models;
using TestManager.App.Services;

namespace TestManager.App.ViewModels;

public partial class RequirementsViewModel : ViewModelBase
{
    private readonly ApiClient api;

    public ObservableCollection<RequirementResponse> Items { get; } = new();

    [ObservableProperty] private string newTitle = string.Empty;
    [ObservableProperty] private string newDescription = string.Empty;
    [ObservableProperty] private string statusMessage = string.Empty;

    public RequirementsViewModel(ApiClient api)
    {
        this.api = api;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var items = await api.GetRequirementsAsync();
            Items.Clear();
            foreach (var item in items)
                Items.Add(item);

            StatusMessage = $"Вимог: {Items.Count}";
        }
        catch (HttpRequestException)
        {
            StatusMessage = "Не вдалося підключитися до Api. Чи запущений він?";
        }
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            StatusMessage = "Введіть назву вимоги";
            return;
        }

        try
        {
            var created = await api.CreateRequirementAsync(NewTitle.Trim(), NewDescription.Trim());
            if (created is not null)
                Items.Add(created);

            NewTitle = string.Empty;
            NewDescription = string.Empty;
            StatusMessage = $"Вимог: {Items.Count}";
        }
        catch (HttpRequestException)
        {
            StatusMessage = "Не вдалося зберегти: Api недоступний";
        }
    }
}