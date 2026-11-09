using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TestManager.App.Services;

namespace TestManager.App.ViewModels;

public partial class UsersViewModel : ViewModelBase
{
    private readonly ApiClient api;

    public ObservableCollection<TileViewModel> UserTiles { get; } = new();
    public string[] RoleOptions { get; } = { "Тестувальник", "Розробник" };

    [ObservableProperty] private bool isAdding;
    [ObservableProperty] private string newName = string.Empty;
    [ObservableProperty] private string selectedRole = "Тестувальник";
    [ObservableProperty] private string statusMessage = string.Empty;

    public UsersViewModel(ApiClient api)
    {
        this.api = api;
        _ = LoadAsync();
    }

    private static string Describe(HttpRequestException ex) =>
        ex.StatusCode is null ? "Не вдалося підключитися до Api. Чи запущений він?" : ex.Message;

    private static string RoleLabel(string role) => role switch
    {
        "Tester" => "Тестувальник",
        "Developer" => "Розробник",
        _ => role
    };

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var users = await api.GetUsersAsync();

            UserTiles.Clear();
            foreach (var user in users.OrderBy(u => u.Role).ThenBy(u => u.Name))
                UserTiles.Add(new TileViewModel(user.Name, RoleLabel(user.Role), false, false, () => { }));

            UserTiles.Add(new TileViewModel("+", "Додати користувача", true, true, ShowAddForm));
            StatusMessage = $"Користувачів: {users.Count}";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }

    private void ShowAddForm()
    {
        IsAdding = true;
        StatusMessage = string.Empty;
    }

    [RelayCommand]
    private void CancelForm() => IsAdding = false;

    [RelayCommand]
    private async Task CreateUserAsync()
    {
        if (string.IsNullOrWhiteSpace(NewName))
        {
            StatusMessage = "Введіть ім'я";
            return;
        }

        var role = SelectedRole == "Розробник" ? "Developer" : "Tester";

        try
        {
            await api.CreateUserAsync(NewName.Trim(), role);

            NewName = string.Empty;
            IsAdding = false;

            await LoadAsync();
            StatusMessage = "Користувача створено";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }
}