using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TestManager.App.Services;

namespace TestManager.App.ViewModels;

public class MatrixRowViewModel
{
    public string Requirement { get; init; } = string.Empty;
    public string TestCase { get; init; } = string.Empty;
    public string Result { get; init; } = string.Empty;
    public string Defects { get; init; } = string.Empty;
    public bool IsGap { get; init; }
}

public partial class ReportsViewModel : ViewModelBase
{
    private readonly ApiClient api;

    public ObservableCollection<TileViewModel> MetricTiles { get; } = new();
    public ObservableCollection<MatrixRowViewModel> Rows { get; } = new();

    [ObservableProperty] private string statusMessage = string.Empty;

    public ReportsViewModel(ApiClient api)
    {
        this.api = api;
        _ = LoadAsync();
    }

    private static string Describe(HttpRequestException ex) =>
        ex.StatusCode is null ? "Не вдалося підключитися до Api. Чи запущений він?" : ex.Message;

    private static string ResultLabel(string? status) => status switch
    {
        null => "ще не виконувався",
        "Untested" => "Не виконано",
        "Passed" => "Пройдено",
        "Failed" => "Провалено",
        "Blocked" => "Заблоковано",
        _ => status
    };

    private static string DefectStatusLabel(string status) => status switch
    {
        "New" => "новий",
        "InProgress" => "в роботі",
        "Fixed" => "виправлено",
        "Verified" => "верифіковано",
        _ => status
    };

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var metrics = await api.GetMetricsAsync();
            var rows = await api.GetTraceabilityAsync();

            MetricTiles.Clear();
            if (metrics is not null)
            {
                MetricTiles.Add(new TileViewModel(
                    $"{metrics.CoveragePercent:0.#} %", "Покриття вимог тестами", false, false, () => { }));
                MetricTiles.Add(new TileViewModel(
                    $"{metrics.DefectDensity:0.##}", "Дефектів на один кейс", false, false, () => { }));
            }

            var gaps = rows.Count(r => r.TestCaseId is null);
            MetricTiles.Add(new TileViewModel(
                gaps.ToString(), "Вимог без жодного тесту", false, false, () => { })
            { Status = gaps > 0 ? "Failed" : "Passed" });

            Rows.Clear();
            foreach (var row in rows)
            {
                var isGap = row.TestCaseId is null;

                Rows.Add(new MatrixRowViewModel
                {
                    Requirement = row.RequirementTitle,
                    TestCase = isGap ? "— не покрито жодним кейсом —" : row.TestCaseTitle ?? string.Empty,
                    Result = isGap ? "—" : ResultLabel(row.LastStatus),
                    Defects = row.Defects.Count == 0
                        ? "—"
                        : string.Join("; ", row.Defects.Select(d => $"{d.Title} ({DefectStatusLabel(d.Status)})")),
                    IsGap = isGap
                });
            }

            StatusMessage = $"Рядків у матриці: {Rows.Count}";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = Describe(ex);
        }
    }
}