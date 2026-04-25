using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ZeleznicnaStanica.Interfaces.Services;

namespace ZeleznicnaStanica.ViewModels;

public partial class ControlPanelViewModel : ObservableObject
{
   private readonly IStationService _stationService;
   
   [ObservableProperty] private bool _isConnected = false;
   [ObservableProperty] private string _connectionStatus = "Disconnected";
   
    public ControlPanelViewModel(IStationService stationService)
    {
        _stationService = stationService;
    }
    
    [RelayCommand]
    private void ToggleConnection()
    {
        if (_stationService.IsConnected)
        {
            _stationService.Disconnect();
        }
        else
        {
            _stationService.Connect();
        }
        
        IsConnected = _stationService.IsConnected;
        ConnectionStatus = _stationService.ConnectionStatus;
    }
}