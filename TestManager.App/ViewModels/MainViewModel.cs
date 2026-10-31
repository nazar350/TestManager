using TestManager.App.Services;

namespace TestManager.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public RequirementsViewModel Requirements { get; }

    public MainViewModel()
    {
        var api = new ApiClient();
        Requirements = new RequirementsViewModel(api);
    }
}