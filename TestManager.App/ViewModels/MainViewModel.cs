using TestManager.App.Services;

namespace TestManager.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public RequirementsViewModel Requirements { get; }
    public SuitesViewModel Suites { get; }
    public RunsViewModel Runs { get; }

    public MainViewModel()
    {
        var api = new ApiClient();
        Requirements = new RequirementsViewModel(api);
        Suites = new SuitesViewModel(api);
        Runs = new RunsViewModel(api);
    }
}