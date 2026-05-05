using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ZeleznicnaStanica.Interfaces.Services;
using ZeleznicnaStanica.Services;
using ZeleznicnaStanica.ViewModels;
using ZeleznicnaStanica.Views;

namespace ZeleznicnaStanica
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection.AddSingleton<IPlcService, PlcService>();
            serviceCollection.AddSingleton<IStationService, StationService>();
            serviceCollection.AddSingleton<ITrainService, TrainService>();
            serviceCollection.AddSingleton<DetectorMapService>();
            serviceCollection.AddSingleton<TrainJunctionService>();
            serviceCollection.AddSingleton<MainWindowViewModel>();
            serviceCollection.AddSingleton<MainWindow>();
            serviceCollection.AddSingleton<ControlPanelViewModel>();
            serviceCollection.AddSingleton<TrackViewModel>();
            
            var serviceProvider = serviceCollection.BuildServiceProvider();
            
            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
            
            
            base.OnStartup(e);
        }
    }
}
