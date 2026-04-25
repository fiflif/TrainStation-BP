using System.Drawing.Printing;
using CommunityToolkit.Mvvm.ComponentModel;
using ZeleznicnaStanica.Interfaces.Services;
using System.Collections.ObjectModel;
using System.Timers;
using CommunityToolkit.Mvvm.ComponentModel;
using ZeleznicnaStanica.Interfaces.Services;
using ZeleznicnaStanica.Models;


namespace ZeleznicnaStanica.Services;

public partial class StationService : ObservableObject, IStationService
{
    private readonly IPlcService _plcService;
    private readonly System.Timers.Timer _pollTimer;
    
    [ObservableProperty] private bool _isConnected;
    [ObservableProperty] private string _connectionStatus = "Disconnected";

    // V1_POS–V8_POS: Q1.4–Q2.3
    [ObservableProperty] private bool _isV1Switched;
    [ObservableProperty] private bool _isV2Switched;
    [ObservableProperty] private bool _isV3Switched;
    [ObservableProperty] private bool _isV4Switched;
    [ObservableProperty] private bool _isV5Switched;
    [ObservableProperty] private bool _isV6Switched;
    [ObservableProperty] private bool _isV7Switched;
    [ObservableProperty] private bool _isV8Switched;
    
    public StationService(IPlcService plcService)
    {
        _plcService = plcService;
        _pollTimer = new System.Timers.Timer(200);
        _pollTimer.Elapsed += OnPollTick;
        _pollTimer.AutoReset = true;
    }

    public void Connect()
    {
        try
        {
            _plcService.Connect();
            IsConnected = true;
            ConnectionStatus = "Connected";
            _pollTimer.Start();
        }
        catch (Exception ex)
        {
            IsConnected = false;
            ConnectionStatus = $"Error: {ex.Message}";
        }
    }

    public void Disconnect()
    {
        try
        {
            _pollTimer.Stop();
            _plcService.Disconnect();
            IsConnected = false;
            ConnectionStatus = "Disconnected";
        }
        catch (Exception ex)
        {
            ConnectionStatus = $"Error: {ex.Message}";
        }
    }

    private void OnPollTick(object? sender, ElapsedEventArgs e)
    {
        try
        {
            bool v1 = _plcService.ReadOutput(1, 4);
            bool v2 = _plcService.ReadOutput(1, 5);
            bool v3 = _plcService.ReadOutput(1, 6);
            bool v4 = _plcService.ReadOutput(1, 7);
            bool v5 = _plcService.ReadOutput(2, 0);
            bool v6 = _plcService.ReadOutput(2, 1);
            bool v7 = _plcService.ReadOutput(2, 2);
            bool v8 = _plcService.ReadOutput(2, 3);

            App.Current.Dispatcher.Invoke(() =>
            {
                IsV1Switched = v1;
                IsV2Switched = v2;
                IsV3Switched = v3;
                IsV4Switched = v4;
                IsV5Switched = v5;
                IsV6Switched = v6;
                IsV7Switched = v7;
                IsV8Switched = v8;
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Poll error: {ex.Message}");
        }
    }
}