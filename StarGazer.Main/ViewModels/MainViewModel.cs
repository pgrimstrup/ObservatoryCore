using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging;
using StarGazer.Framework.Interfaces;

namespace StarGazer.Main.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    public ILogger Logger { get; init; }
    public IStarGazerCore Core { get; init; }

    public ObservableCollection<PluginViewModel> Plugins { get; } = new ();

    public string Greeting => "Welcome to StarGazer!";

    public MainViewModel(IStarGazerCore core, ILogger<MainViewModel> logger)
    {
        Core = core;
        Logger = logger;
    }

    public void Start()
    {
        
    }
}
