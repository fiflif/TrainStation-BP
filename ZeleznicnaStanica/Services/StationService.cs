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
            // ── Signals N1–N12 (%Q0.0–%Q1.3) ───────────────────────────────
            bool n1  = _plcService.ReadOutput(0, 0);
            bool n2  = _plcService.ReadOutput(0, 1);
            bool n3  = _plcService.ReadOutput(0, 2);
            bool n4  = _plcService.ReadOutput(0, 3);
            bool n5  = _plcService.ReadOutput(0, 4);
            bool n6  = _plcService.ReadOutput(0, 5);
            bool n7  = _plcService.ReadOutput(0, 6);
            bool n8  = _plcService.ReadOutput(0, 7);
            bool n9  = _plcService.ReadOutput(1, 0);
            bool n10 = _plcService.ReadOutput(1, 1);
            bool n11 = _plcService.ReadOutput(1, 2);
            bool n12 = _plcService.ReadOutput(1, 3);

            // ── Switch positions V1_POS–V8_POS (%Q1.4–%Q2.3) ───────────────
            bool v1 = _plcService.ReadOutput(1, 4);
            bool v2 = _plcService.ReadOutput(1, 5);
            bool v3 = _plcService.ReadOutput(1, 6);
            bool v4 = _plcService.ReadOutput(1, 7);
            bool v5 = _plcService.ReadOutput(2, 0);
            bool v6 = _plcService.ReadOutput(2, 1);
            bool v7 = _plcService.ReadOutput(2, 2);
            bool v8 = _plcService.ReadOutput(2, 3);

            // ── Occupancy D1_OCC–D12_OCC (%Q2.4–%Q3.7) ─────────────────────
            bool d1occ  = _plcService.ReadOutput(2, 4);
            bool d2occ  = _plcService.ReadOutput(2, 5);
            bool d3occ  = _plcService.ReadOutput(2, 6);
            bool d4occ  = _plcService.ReadOutput(2, 7);
            bool d5occ  = _plcService.ReadOutput(3, 0);
            bool d6occ  = _plcService.ReadOutput(3, 1);
            bool d7occ  = _plcService.ReadOutput(3, 2);
            bool d8occ  = _plcService.ReadOutput(3, 3);
            bool d9occ  = _plcService.ReadOutput(3, 4);
            bool d10occ = _plcService.ReadOutput(3, 5);
            bool d11occ = _plcService.ReadOutput(3, 6);
            bool d12occ = _plcService.ReadOutput(3, 7);

            var state = new StationState(v1, v2, v3, v4, v5, v6, v7, v8)
            {
                IsN1Active  = n1,  IsN2Active  = n2,  IsN3Active  = n3,  IsN4Active  = n4,
                IsN5Active  = n5,  IsN6Active  = n6,  IsN7Active  = n7,  IsN8Active  = n8,
                IsN9Active  = n9,  IsN10Active = n10, IsN11Active = n11, IsN12Active = n12,

                IsD1Occupied  = d1occ,  IsD2Occupied  = d2occ,  IsD3Occupied  = d3occ,
                IsD4Occupied  = d4occ,  IsD5Occupied  = d5occ,  IsD6Occupied  = d6occ,
                IsD7Occupied  = d7occ,  IsD8Occupied  = d8occ,  IsD9Occupied  = d9occ,
                IsD10Occupied = d10occ, IsD11Occupied = d11occ, IsD12Occupied = d12occ,
            };

            StationStateUpdated.Invoke(this, new StationStateUpdatedEventArgs(state));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Poll error: {ex.Message}");
        }
    }
}
