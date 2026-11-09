using TestManager.App.Services;

namespace TestManager.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public RequirementsViewModel Requirements { get; }
    public SuitesViewModel Suites { get; }
    public RunsViewModel Runs { get; }
    public DefectsViewModel Defects { get; }
    public ReportsViewModel Reports { get; }
    public UsersViewModel Users { get; }
    public MainViewModel()
    {
        var api = new ApiClient();
        Requirements = new RequirementsViewModel(api);
        Suites = new SuitesViewModel(api);
        Runs = new RunsViewModel(api);
        Defects = new DefectsViewModel(api);
        Reports = new ReportsViewModel(api);
        Users = new UsersViewModel(api);
    }
}