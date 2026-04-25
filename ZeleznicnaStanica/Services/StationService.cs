using ZeleznicnaStanica.Interfaces.Services;
using System.Timers;
using ZeleznicnaStanica.Events;
using ZeleznicnaStanica.Models;


namespace ZeleznicnaStanica.Services;

public class StationService : IStationService
{
    public event EventHandler<StationStateUpdatedEventArgs> StationStateUpdated;
    private readonly IPlcService _plcService;
    private readonly System.Timers.Timer _pollTimer;

    public bool IsConnected => _plcService.IsConnected;
    public string ConnectionStatus { get; private set; } = "Disconnected";
    
    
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
            ConnectionStatus = "Connected";
            _pollTimer.Start();
        }
        catch (Exception ex)
        {
            ConnectionStatus = $"Error: {ex.Message}";
        }
    }

    public void Disconnect()
    {
        try
        {
            _pollTimer.Stop();
            _plcService.Disconnect();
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
            
            var state = new StationState(v1, v2, v3, v4, v5, v6, v7, v8);
            StationStateUpdated.Invoke(this, new StationStateUpdatedEventArgs(state));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Poll error: {ex.Message}");
        }
    }
}