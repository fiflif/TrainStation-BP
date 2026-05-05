using System.Collections.Generic;
using ZeleznicnaStanica.Models;

namespace ZeleznicnaStanica.Services;

/// <summary>
/// Resolves the next waypoint segment for a train when it arrives at a junction node.
/// No full route is ever pre-built — decisions are made live using current switch state.
///
/// Track geometry (canvas coordinates):
///   T1  Y=350  X=80..2300   upper main line
///   T2  Y=450  X=80..2300   lower main line
///   T3  Y=200  X=850..1550  platform 1 siding
///   T4  Y=600  X=850..1550  platform 2 siding
///
/// Switch nodes:
///   V8  (2200, T1)  RTL blade — pair with V7 for T1→T2 crossover
///   V7  (1800, T2)  LTR blade — pair with V8 for T2→T1 crossover
///   V5  (1700, T1)  RTL blade — T1→T3 divert
///   V6  (1700, T2)  RTL blade after crossover — T2→T4 divert; also LTR T4 exit
///   V3  (700,  T1)  RTL exit from T3 / LTR entry to T3
///   V4  (700,  T2)  RTL exit from T4 / LTR entry to T4
///   V2  (600,  T2)  LTR blade — pair with V1 for T2→T1 crossover
///   V1  (200,  T1)  RTL blade — pair with V2 for T1→T2 crossover
///
/// X=1200 is always a waypoint on every straight track segment (T1, T2, T3, T4)
/// so that StopsAtPlatform trains can dwell there regardless of which track they are on.
///
/// RTL: normal/express/passenger enter (2420, T1); FixTrain enters (2420, T2)
/// LTR: normal/express/passenger enter (-120, T2); FixTrain enters (-120, T1)
/// </summary>
public class TrainJunctionService
{
    private const double T1 = 350, T2 = 450, T3 = 200, T4 = 600;
    private const double LEFT_EDGE  = -120;
    private const double RIGHT_EDGE =  2420;
    private const double TOL        =   2.0;

    public static (double X, double Y) SpawnPoint(TrainType type, TrainDirection dir)
    {
        if (dir == TrainDirection.RightToLeft)
            return type == TrainType.FixTrain ? (RIGHT_EDGE, T2) : (RIGHT_EDGE, T1);
        else
            return type == TrainType.FixTrain ? (LEFT_EDGE, T1) : (LEFT_EDGE, T2);
    }

    public List<(double X, double Y)> ResolveNext(double x, double y, TrainDirection dir, StationState s)
        => dir == TrainDirection.RightToLeft ? ResolveRTL(x, y, s) : ResolveLTR(x, y, s);

    // =========================================================================
    // RTL — train moves left (decreasing X)
    // =========================================================================
    private static List<(double X, double Y)> ResolveRTL(double x, double y, StationState s)
    {
        var wp = new List<(double X, double Y)>();

        // ── Entry: normal/express/passenger on T1 ────────────────────────────
        if (Near(x, RIGHT_EDGE) && Near(y, T1))
        {
            wp.Add((2200, T1));
            return wp;
        }

        // ── Entry: FixTrain on T2 ─────────────────────────────────────────────
        if (Near(x, RIGHT_EDGE) && Near(y, T2))
        {
            wp.Add((1800, T2));
            return wp;
        }

        // ── V8 node (2200, T1) ───────────────────────────────────────────────
        if (Near(x, 2200) && Near(y, T1))
        {
            if (s.IsV8Switched && s.IsV7Switched)
                wp.Add((1800, T2));   // crossover T1→T2
            else
                wp.Add((1700, T1));   // stay T1, head to V5
            return wp;
        }

        // ── V5 node (1700, T1) ───────────────────────────────────────────────
        if (Near(x, 1700) && Near(y, T1))
        {
            if (s.IsV5Switched)
                wp.Add((1550, T3));   // divert to platform 1 siding
            else
                wp.Add((1200, T1));   // straight through T1, dwell point first
            return wp;
        }

        // ── T1 straight-through dwell point (1200, T1) ───────────────────────
        if (Near(x, 1200) && Near(y, T1))
        {
            wp.Add((700, T1));
            return wp;
        }

        // ── Platform 1 siding entry (1550, T3) ───────────────────────────────
        if (Near(x, 1550) && Near(y, T3))
        {
            wp.Add((1200, T3));
            return wp;
        }

        // ── Platform 1 siding dwell (1200, T3) ───────────────────────────────
        if (Near(x, 1200) && Near(y, T3))
        {
            wp.Add((850, T3));
            return wp;
        }

        // ── V3 exit from T3 (850, T3) ────────────────────────────────────────
        if (Near(x, 850) && Near(y, T3))
        {
            wp.Add((700, T1));   // diagonal T3→T1
            return wp;
        }

        // ── V3 node on T1 (700, T1) ──────────────────────────────────────────
        if (Near(x, 700) && Near(y, T1))
        {
            wp.Add((200, T1));
            return wp;
        }

        // ── V1 node (200, T1) ────────────────────────────────────────────────
        if (Near(x, 200) && Near(y, T1))
        {
            wp.Add((LEFT_EDGE, T1));
            return wp;
        }

        // ── V7 node (1800, T2) — via V8/V7 crossover or FixTrain entry ───────
        if (Near(x, 1800) && Near(y, T2))
        {
            wp.Add((1700, T2));   // always step to V6 node first
            return wp;
        }

        if (Near(x, 1700) && Near(y, T2))
        {
            if (s.IsV6Switched)
                wp.Add((1550, T4));   // diagonal T2→T4
            else
                wp.Add((1200, T2));   // straight through T2, dwell point
            return wp;
        }

        // ── T2 straight-through dwell point (1200, T2) ───────────────────────
        if (Near(x, 1200) && Near(y, T2))
        {
            wp.Add((700, T2));
            return wp;
        }

        // ── Platform 2 siding entry (1550, T4) ───────────────────────────────
        if (Near(x, 1550) && Near(y, T4))
        {
            wp.Add((1200, T4));
            return wp;
        }

        // ── Platform 2 siding dwell (1200, T4) ───────────────────────────────
        if (Near(x, 1200) && Near(y, T4))
        {
            wp.Add((850, T4));
            return wp;
        }

        // ── V4 exit from T4 (850, T4) ────────────────────────────────────────
        if (Near(x, 850) && Near(y, T4))
        {
            wp.Add((700, T2));   // diagonal T4→T2
            return wp;
        }

        // ── V4 node on T2 (700, T2) ──────────────────────────────────────────
        if (Near(x, 700) && Near(y, T2))
        {
            wp.Add((600, T2));
            return wp;
        }

        // ── V2 node (600, T2) ────────────────────────────────────────────────
        if (Near(x, 600) && Near(y, T2))
        {
            if (s.IsV2Switched && s.IsV1Switched)
                wp.Add((200, T1));        // diagonal T2→T1
            else
                wp.Add((LEFT_EDGE, T2));  // exit T2 left
            return wp;
        }

        return wp;
    }

    // =========================================================================
    // LTR — train moves right (increasing X)
    // =========================================================================
    private static List<(double X, double Y)> ResolveLTR(double x, double y, StationState s)
    {
        var wp = new List<(double X, double Y)>();

        // ── Entry: normal/express/passenger on T2 ────────────────────────────
        if (Near(x, LEFT_EDGE) && Near(y, T2))
        {
            wp.Add((600, T2));
            return wp;
        }

        // ── Entry: FixTrain on T1 ─────────────────────────────────────────────
        if (Near(x, LEFT_EDGE) && Near(y, T1))
        {
            wp.Add((200, T1));
            return wp;
        }

        // ── V1 node (200, T1) — FixTrain crosses to T2 ───────────────────────
        if (Near(x, 200) && Near(y, T1))
        {
            wp.Add((600, T2));   // diagonal T1→T2 (PLC ensures V1+V2 are set)
            return wp;
        }

        // ── V2 node (600, T2) ────────────────────────────────────────────────
        if (Near(x, 600) && Near(y, T2))
        {
            wp.Add((700, T2));
            return wp;
        }

        // ── V4 node (700, T2) ────────────────────────────────────────────────
        if (Near(x, 700) && Near(y, T2))
        {
            if (s.IsV4Switched)
                wp.Add((850, T4));   // divert to platform 2 siding
            else
                wp.Add((1200, T2));  // straight through T2, dwell point first
            return wp;
        }

        // ── T2 straight-through dwell point (1200, T2) ───────────────────────
        if (Near(x, 1200) && Near(y, T2))
        {
            wp.Add((1700, T2));
            return wp;
        }

        // ── Platform 2 siding entry (850, T4) ────────────────────────────────
        if (Near(x, 850) && Near(y, T4))
        {
            wp.Add((1200, T4));
            return wp;
        }

        // ── Platform 2 siding dwell (1200, T4) ───────────────────────────────
        if (Near(x, 1200) && Near(y, T4))
        {
            wp.Add((1550, T4));
            return wp;
        }

        // ── V6 exit from T4 (1550, T4) ───────────────────────────────────────
        if (Near(x, 1550) && Near(y, T4))
        {
            wp.Add((1700, T2));   // diagonal T4→T2
            return wp;
        }

        // ── V6 node on T2 (1700, T2) ─────────────────────────────────────────
        if (Near(x, 1700) && Near(y, T2))
        {
            wp.Add((1800, T2));
            return wp;
        }

        // ── V7 node (1800, T2) ───────────────────────────────────────────────
        if (Near(x, 1800) && Near(y, T2))
        {
            if (s.IsV7Switched && s.IsV8Switched)
                wp.Add((2200, T1));        // crossover T2→T1
            else
                wp.Add((RIGHT_EDGE, T2));  // exit T2 right
            return wp;
        }

        // ── V8 node (2200, T1) — arrived via V7/V8 crossover ─────────────────
        if (Near(x, 2200) && Near(y, T1))
        {
            wp.Add((RIGHT_EDGE, T1));
            return wp;
        }

        // ── V3 node (700, T1) — edge case: LTR train on T1 ──────────────────
        if (Near(x, 700) && Near(y, T1))
        {
            if (s.IsV3Switched)
                wp.Add((850, T3));   // divert to platform 1 siding
            else
                wp.Add((1200, T1)); // straight through T1, dwell point first
            return wp;
        }

        // ── T1 straight-through dwell point (1200, T1) ───────────────────────
        if (Near(x, 1200) && Near(y, T1))
        {
            wp.Add((1700, T1));
            return wp;
        }

        // ── Platform 1 siding entry (850, T3) ────────────────────────────────
        if (Near(x, 850) && Near(y, T3))
        {
            wp.Add((1200, T3));
            return wp;
        }

        // ── Platform 1 siding dwell (1200, T3) ───────────────────────────────
        if (Near(x, 1200) && Near(y, T3))
        {
            wp.Add((1550, T3));
            return wp;
        }

        // ── V5 exit from T3 (1550, T3) ───────────────────────────────────────
        if (Near(x, 1550) && Near(y, T3))
        {
            wp.Add((1700, T1));   // diagonal T3→T1
            return wp;
        }

        // ── V5 node on T1 (1700, T1) ─────────────────────────────────────────
        if (Near(x, 1700) && Near(y, T1))
        {
            wp.Add((2200, T1));
            return wp;
        }

        return wp;
    }

    private static bool Near(double a, double b) => Math.Abs(a - b) <= TOL;
}
