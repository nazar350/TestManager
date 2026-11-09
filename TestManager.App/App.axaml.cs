using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using System.Threading.Tasks;
using TestManager.App.Services;
using TestManager.App.ViewModels;
using TestManager.App.Views;

namespace TestManager.App;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow { Title = "TestManager: запуск сервера…" };
            desktop.MainWindow = window;

            var launcher = new ApiLauncher();
            desktop.Exit += (_, _) => launcher.Stop();

            _ = StartAsync(window, launcher);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static async Task StartAsync(MainWindow window, ApiLauncher launcher)
    {
        var ready = await launcher.EnsureRunningAsync();
        window.DataContext = new MainViewModel();

        window.Title = ready
            ? "TestManager"
            : $"TestManager: Api недоступний ({launcher.Error})";
    }
}