using CommunityToolkit.Mvvm.ComponentModel;

namespace ZeleznicnaStanica.Models;

public partial class StationState() : ObservableObject
{
    // ── Switch positions V1_POS–V8_POS (%Q1.4–%Q2.3) ──────────────────────
    [ObservableProperty] private bool _isV1Switched = false;  // %Q1.4
    [ObservableProperty] private bool _isV2Switched = false;  // %Q1.5
    [ObservableProperty] private bool _isV3Switched = false;  // %Q1.6
    [ObservableProperty] private bool _isV4Switched = false;  // %Q1.7
    [ObservableProperty] private bool _isV5Switched = false;  // %Q2.0
    [ObservableProperty] private bool _isV6Switched = false;  // %Q2.1
    [ObservableProperty] private bool _isV7Switched = false;  // %Q2.2
    [ObservableProperty] private bool _isV8Switched = false;  // %Q2.3

    // ── Signals N1–N12 (%Q0.0–%Q1.3) — true = clear (green), false = stop (red) ──
    [ObservableProperty] private bool _isN1Active  = false;  // %Q0.0
    [ObservableProperty] private bool _isN2Active  = false;  // %Q0.1
    [ObservableProperty] private bool _isN3Active  = false;  // %Q0.2
    [ObservableProperty] private bool _isN4Active  = false;  // %Q0.3
    [ObservableProperty] private bool _isN5Active  = false;  // %Q0.4
    [ObservableProperty] private bool _isN6Active  = false;  // %Q0.5
    [ObservableProperty] private bool _isN7Active  = false;  // %Q0.6
    [ObservableProperty] private bool _isN8Active  = false;  // %Q0.7
    [ObservableProperty] private bool _isN9Active  = false;  // %Q1.0
    [ObservableProperty] private bool _isN10Active = false;  // %Q1.1
    [ObservableProperty] private bool _isN11Active = false;  // %Q1.2
    [ObservableProperty] private bool _isN12Active = false;  // %Q1.3

    // ── Detector inputs D1–D12 (%I0.0–%I1.3) — written by simulation ───────
    [ObservableProperty] private bool _isD1Active  = false;  // %I0.0
    [ObservableProperty] private bool _isD2Active  = false;  // %I0.1
    [ObservableProperty] private bool _isD3Active  = false;  // %I0.2
    [ObservableProperty] private bool _isD4Active  = false;  // %I0.3
    [ObservableProperty] private bool _isD5Active  = false;  // %I0.4
    [ObservableProperty] private bool _isD6Active  = false;  // %I0.5
    [ObservableProperty] private bool _isD7Active  = false;  // %I0.6
    [ObservableProperty] private bool _isD8Active  = false;  // %I0.7
    [ObservableProperty] private bool _isD9Active  = false;  // %I1.0
    [ObservableProperty] private bool _isD10Active = false;  // %I1.1
    [ObservableProperty] private bool _isD11Active = false;  // %I1.2
    [ObservableProperty] private bool _isD12Active = false;  // %I1.3

    // ── Occupancy outputs D1_OCC–D12_OCC (%Q2.4–%Q3.7) — read from PLC ────
    // PLC sets these based on detector input logic
    [ObservableProperty] private bool _isD1Occupied  = false;  // %Q2.4
    [ObservableProperty] private bool _isD2Occupied  = false;  // %Q2.5
    [ObservableProperty] private bool _isD3Occupied  = false;  // %Q2.6
    [ObservableProperty] private bool _isD4Occupied  = false;  // %Q2.7
    [ObservableProperty] private bool _isD5Occupied  = false;  // %Q3.0
    [ObservableProperty] private bool _isD6Occupied  = false;  // %Q3.1
    [ObservableProperty] private bool _isD7Occupied  = false;  // %Q3.2
    [ObservableProperty] private bool _isD8Occupied  = false;  // %Q3.3
    [ObservableProperty] private bool _isD9Occupied  = false;  // %Q3.4
    [ObservableProperty] private bool _isD10Occupied = false;  // %Q3.5
    [ObservableProperty] private bool _isD11Occupied = false;  // %Q3.6
    [ObservableProperty] private bool _isD12Occupied = false;  // %Q3.7

    public StationState(bool isV1Switched, bool isV2Switched, bool isV3Switched, bool isV4Switched,
                        bool isV5Switched, bool isV6Switched, bool isV7Switched, bool isV8Switched) : this()
    {
        _isV1Switched = isV1Switched;
        _isV2Switched = isV2Switched;
        _isV3Switched = isV3Switched;
        _isV4Switched = isV4Switched;
        _isV5Switched = isV5Switched;
        _isV6Switched = isV6Switched;
        _isV7Switched = isV7Switched;
        _isV8Switched = isV8Switched;
    }
}
