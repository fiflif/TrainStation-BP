using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ZeleznicnaStanica.Interfaces.Services;

namespace ZeleznicnaStanica.ViewModels;

public partial class ControlPanelViewModel : ObservableObject
{
    private readonly IPlcService _plcService;
    
    [ObservableProperty]
    private bool _isConnected;
        
    [ObservableProperty]
    private string _connectionStatus = "Disconnected";
    
    public ControlPanelViewModel(IPlcService plcService)
    {
        _plcService = plcService;
    }
    
    [RelayCommand]
    private void ToggleConnection()
    {
        try
        {
            if (_isConnected)
            {
                _plcService.Disconnect();
                IsConnected = false;
                ConnectionStatus = "Disconnected";
            }
            else
            {
                _plcService.Connect();
                IsConnected = true;
                ConnectionStatus = "Connected";
            }
        }
        catch (Exception ex)
        {
            IsConnected = false;
            ConnectionStatus = $"Error: {ex.Message}";
        }
    }
}