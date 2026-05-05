using System.Collections.Generic;

namespace ZeleznicnaStanica.Services;

public record SignalEntry(
    int    Id,
    double X,
    double TrackY,
    bool   FacesRight  // true = → (LTR trains read this), false = ← (RTL trains read this)
);

public static class SignalMap
{
    public static readonly IReadOnlyList<SignalEntry> All = new List<SignalEntry>
    {
        new(1,   110,  350, true),   // N1  T1 →  LTR on T1
        new(2,   110,  450, true),   // N2  T2 →  LTR on T2
        new(3,   920,  200, false),  // N3  T3 ←  RTL on T3
        new(4,   920,  350, false),  // N4  T1 ←  RTL on T1
        new(5,   920,  450, false),  // N5  T2 ←  RTL on T2
        new(6,   920,  600, false),  // N6  T4 ←  RTL on T4
        new(7,  1480,  200, true),   // N7  T3 →  LTR on T3  ← was wrong before
        new(8,  1480,  350, true),   // N8  T1 →  LTR on T1  ← was wrong before
        new(9,  1480,  450, true),   // N9  T2 →  LTR on T2  ← was wrong before
        new(10, 1480,  600, true),   // N10 T4 →  LTR on T4  ← was wrong before
        new(11, 2250,  350, false),  // N11 T1 ←  RTL on T1
        new(12, 2250,  450, false),  // N12 T2 ←  RTL on T2
    };
}