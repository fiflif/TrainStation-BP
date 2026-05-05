using System;

namespace ZeleznicnaStanica.Models;

/// <summary>
/// Maps a detector ID to its canvas region.
/// Contains() returns true if the given canvas point falls inside this zone.
/// 25 px vertical tolerance handles diagonal track segments.
/// </summary>
public record DetectorZone(int DetectorId, double TrackY, double XMin, double XMax)
{
    public bool Contains(double cx, double cy)
        => cx >= XMin && cx <= XMax && Math.Abs(cy - TrackY) < 25;
}