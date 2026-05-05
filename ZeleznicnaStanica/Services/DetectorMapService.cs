using System.Collections.Generic;
using ZeleznicnaStanica.Models;

namespace ZeleznicnaStanica.Services;

/// <summary>
/// All 12 detector zones mapped from TrackView.xaml geometry.
///
/// Entry sentinels (PLC checks these to know a train is approaching):
///   D1  T1 (Y=350)  X=80..200      entry T1 left, before V1
///   D2  T2 (Y=450)  X=80..600      entry T2 left, before V2
///   D11 T1 (Y=350)  X=1700..2300   entry T1 right, before V8
///   D12 T2 (Y=450)  X=1800..2300   entry T2 right, before V7
///
/// Internal section detectors (paired — both must be clear for section to be free):
///   D4+D8   T1 middle  X=700..1700   D4: 700..1200  D8: 1200..1700
///   D5+D9   T2 middle  X=700..1800   D5: 700..1200  D9: 1200..1800
///   D3+D7   T3 siding  X=850..1550   D3: 850..1200  D7: 1200..1550
///   D6+D10  T4 siding  X=850..1550   D6: 850..1200  D10: 1200..1550
/// </summary>
public class DetectorMapService
{
    private const double T1 = 350, T2 = 450, T3 = 200, T4 = 600;

    public readonly IReadOnlyList<DetectorZone> Zones = new List<DetectorZone>
    {
        // ── Entry sentinels (extend to spawn edges so waiting trains are detected)
        new(1,  T1, -120,  200),   // D1  T1 left entry  (spawn edge → V1)
        new(2,  T2, -120,  600),   // D2  T2 left entry  (spawn edge → V2)
        new(11, T1, 1700, 2420),   // D11 T1 right entry (V5/V8 → spawn edge)
        new(12, T2, 1800, 2420),   // D12 T2 right entry (V7 → spawn edge)

        // ── T1 middle section (D4 + D8) ──────────────────────────────────────
        new(4,  T1,  850, 1200),   // D4  T1 left half  (V3..X=1200)
        new(8,  T1, 1200, 1550),   // D8  T1 right half (X=1200..V5)

        // ── T2 middle section (D5 + D9) ──────────────────────────────────────
        new(5,  T2,  850, 1200),   // D5  T2 left half  (V4..X=1200)
        new(9,  T2, 1200, 1550),   // D9  T2 right half (X=1200..V7)

        // ── T3 platform 1 siding (D3 + D7) ───────────────────────────────────
        new(3,  T3,  850, 1200),   // D3  T3 left half  (V3..X=1200)
        new(7,  T3, 1200, 1550),   // D7  T3 right half (X=1200..V5)

        // ── T4 platform 2 siding (D6 + D10) ──────────────────────────────────
        new(6,  T4,  850, 1200),   // D6  T4 left half  (V4..X=1200)
        new(10, T4, 1200, 1550),   // D10 T4 right half (X=1200..V6)
    };
}
