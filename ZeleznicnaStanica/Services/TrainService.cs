using System.Collections.ObjectModel;
using ZeleznicnaStanica.Interfaces.Services;
using ZeleznicnaStanica.Models;
using ZeleznicnaStanica.Services;

public class TrainService : ITrainService
{
    private readonly IPlcService         _plc;
    private readonly DetectorMapService  _detectorMap;
    private readonly TrainJunctionService _junction;

    private int            _trainCounter       = 0;
    private int            _autoTickCounter    = 0;
    private TrainDirection _nextAutoDirection  = TrainDirection.RightToLeft;

    private const int AutoSpawnInterval  = 60;   // ~3s before first auto spawn  // ticks between auto-queue additions (~10 s)
    private const int ArrivalCountdown   = 200;  // ~10s at 50ms/tick  // ticks before queued train spawns (~15 s)
    private const int MaxOnTrack         = 5;
    private const int MaxQueued          = 5;
    private const int DwellTicks         = 60;   // ~3 s at platform

    private const double RIGHT_EDGE = 2420;
    private const double LEFT_EDGE  = -120;

    private static readonly string[] Origins = { "Bratislava", "Žilina", "Košice", "Praha", "Brno" };
    private static readonly string[] Dests   = { "Trnava", "Nitra", "Trenčín", "Piešťany", "Galanta" };
    private static readonly Random   Rng     = new();

    public ObservableCollection<TrainModel>  Trains        { get; } = new();
    public ObservableCollection<PendingTrain> PendingTrains { get; } = new();
    public bool AutoMode { get; set; } = false;

    public TrainService(IPlcService plc, DetectorMapService detectorMap, TrainJunctionService junction)
    {
        _plc         = plc;
        _detectorMap = detectorMap;
        _junction    = junction;
    }

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>
    /// Manual spawn — adds directly to track (no countdown).
    /// </summary>
    public void SpawnTrain(TrainType type, TrainDirection direction, string origin, string destination)
    {
        if (Trains.Count >= MaxOnTrack) return;
        PlaceOnTrack(type, direction, origin, destination, StopsAtPlatformFor(type));
    }

    /// <summary>
    /// Queue a train with the arrival countdown (used by auto mode).
    /// </summary>
    public void QueueTrain(TrainType type, TrainDirection direction, string origin, string destination)
    {
        if (PendingTrains.Count >= MaxQueued) return;
        bool stops = StopsAtPlatformFor(type);
        var pending = new PendingTrain(
            $"{TypePrefix(type)} {1000 + _trainCounter++}",
            type, direction, origin, destination, stops, ArrivalCountdown);
        PendingTrains.Add(pending);
    }

    public void Tick(StationState state)
    {
        AutoQueueTick();
        PendingQueueTick();

        var toRemove = new List<TrainModel>();

        foreach (var train in Trains)
        {
            if (train.Status == TrainStatus.Gone)
            {
                toRemove.Add(train);
                continue;
            }

            if (train.Status == TrainStatus.AtPlatform)
            {
                HandleDwell(train);
                UpdateDetectors(train);
                continue;
            }

            MoveTrain(train, toRemove, state);
            UpdateDetectors(train);
        }

        foreach (var t in toRemove)
        {
            ClearDetectors(t);
            Trains.Remove(t);
        }
    }

    public void RemoveAll()
    {
        foreach (var t in Trains) ClearDetectors(t);
        Trains.Clear();
        PendingTrains.Clear();
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private void AutoQueueTick()
    {
        if (!AutoMode) return;
        if (Trains.Count + PendingTrains.Count >= MaxOnTrack + MaxQueued) return;

        _autoTickCounter++;
        if (_autoTickCounter < AutoSpawnInterval) return;
        _autoTickCounter = 0;

        var type = Rng.Next(2) == 0 ? TrainType.Passenger : TrainType.Express;
        QueueTrain(type, _nextAutoDirection,
            Origins[Rng.Next(Origins.Length)],
            Dests[Rng.Next(Dests.Length)]);

        _nextAutoDirection = _nextAutoDirection == TrainDirection.RightToLeft
            ? TrainDirection.LeftToRight
            : TrainDirection.RightToLeft;
    }

    private void PendingQueueTick()
    {
        if (PendingTrains.Count == 0) return;

        var next = PendingTrains[0];
        if (next.CountdownTicks > 0)
        {
            next.CountdownTicks -= 1;
            return;
        }

        // Timer expired — spawn if there's a slot, otherwise keep waiting
        if (Trains.Count >= MaxOnTrack) return;

        PendingTrains.RemoveAt(0);
        PlaceOnTrack(next.Type, next.Direction, next.Origin, next.Destination, next.StopsAtPlatform);
    }

    private void PlaceOnTrack(TrainType type, TrainDirection direction,
                               string origin, string destination, bool stops)
    {
        var train = new TrainModel(
            $"{TypePrefix(type)} {1000 + _trainCounter++}",
            type, direction, origin, destination, stops);

        // Set spawn position from junction service
        var (sx, sy) = TrainJunctionService.SpawnPoint(type, direction);
        train.CanvasX = sx;
        train.CanvasY = sy;

        // Immediately resolve first segment so the train has somewhere to go
        var initial = _junction.ResolveNext(sx, sy, direction, new StationState());
        train.Waypoints     = new System.Collections.Generic.List<(double, double)> { (sx, sy) };
        train.Waypoints.AddRange(initial);
        train.WaypointIndex = 0;

        Trains.Add(train);
    }

    private void HandleDwell(TrainModel train)
    {
        if (--train.DwellTicks <= 0)
        {
            train.Status = TrainStatus.Departing;
            train.WaypointIndex++;
        }
    }

    private void MoveTrain(TrainModel train, List<TrainModel> toRemove, StationState state)
    {
        // Stop if a red signal is ahead
        if (IsBlockedBySignal(train, state))
        {
            train.Status = TrainStatus.Waiting;
            return;
        }

        while (train.WaypointIndex >= train.Waypoints.Count - 1)
        {
            // No next waypoint yet — resolve from current position
            var next = _junction.ResolveNext(train.CanvasX, train.CanvasY, train.Direction, state);
            if (next.Count == 0)
            {
                // Exit reached
                train.Status = TrainStatus.Gone;
                toRemove.Add(train);
                return;
            }
            train.Waypoints.AddRange(next);
        }

        var (tx, ty) = train.Waypoints[train.WaypointIndex + 1];
        double dx   = tx - train.CanvasX;
        double dy   = ty - train.CanvasY;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        double spd  = GetSpeed(train.Type);

        if (dist <= spd)
        {
            // Snap to waypoint
            train.CanvasX = tx;
            train.CanvasY = ty;
            train.WaypointIndex++;

            // Check platform dwell — platform midpoints are X=1200 on T3 or T4
            bool atPlatform = Math.Abs(tx - 1200) < 2 &&
                              (Math.Abs(ty - 200) < 2 || Math.Abs(ty - 600) < 2 ||
                   Math.Abs(ty - 350) < 2 || Math.Abs(ty - 450) < 2);
            if (atPlatform && train.StopsAtPlatform && train.Type != TrainType.FixTrain)
            {
                train.Status     = TrainStatus.AtPlatform;
                train.DwellTicks = DwellTicks;
                return;
            }

            // Check exit edges
            if (train.CanvasX >= RIGHT_EDGE - 5 || train.CanvasX <= LEFT_EDGE + 5)
            {
                train.Status = TrainStatus.Gone;
                toRemove.Add(train);
                return;
            }

            // Resolve next segment from this junction node
            var next = _junction.ResolveNext(train.CanvasX, train.CanvasY, train.Direction, state);
            if (next.Count > 0)
                train.Waypoints.AddRange(next);
        }
        else
        {
            // True diagonal interpolation — move along vector, both X and Y proportionally
            double ratio = spd / dist;
            train.CanvasX += dx * ratio;
            train.CanvasY += dy * ratio;
        }

        // Update status label
        if (train.Status != TrainStatus.Waiting)
        {
            train.Status = train.Direction == TrainDirection.RightToLeft
                ? (train.CanvasX > 1200 ? TrainStatus.Approaching : TrainStatus.Departing)
                : (train.CanvasX < 1200 ? TrainStatus.Approaching : TrainStatus.Departing);
        }
    }

    private void UpdateDetectors(TrainModel train)
    {
        double front = train.CanvasX;
        double rear  = train.Direction == TrainDirection.RightToLeft
            ? train.CanvasX + train.Width
            : train.CanvasX - train.Width;
        double cy  = train.CanvasY;
        double mid = (front + rear) / 2;

        foreach (var zone in _detectorMap.Zones)
        {
            bool wasActive = train.ActiveDetectors.Contains(zone.DetectorId);
            bool isActive  = zone.Contains(front, cy)
                          || zone.Contains(mid,   cy)
                          || zone.Contains(rear,  cy);

            if (isActive && !wasActive)
            {
                train.ActiveDetectors.Add(zone.DetectorId);
                WriteDetector(zone.DetectorId, true);
            }
            else if (!isActive && wasActive)
            {
                train.ActiveDetectors.Remove(zone.DetectorId);
                WriteDetector(zone.DetectorId, false);
            }
        }
    }

    private void ClearDetectors(TrainModel train)
    {
        foreach (var id in train.ActiveDetectors)
            WriteDetector(id, false);
        train.ActiveDetectors.Clear();
    }

    private void WriteDetector(int detectorId, bool value)
    {
        if (!_plc.IsConnected) return;
        int zero     = detectorId - 1;
        int byteAddr = zero / 8;
        int bitAddr  = zero % 8;
        try { _plc.WriteInput(byteAddr, bitAddr, value); }
        catch { /* swallow — PLC may have disconnected */ }
    }

    private bool IsBlockedBySignal(TrainModel train, StationState state)
    {
        const double tolerance = 25.0;
        const double lookahead = 80.0;
        bool movingRight = train.Direction == TrainDirection.LeftToRight;

        foreach (var sig in SignalMap.All)
        {
            if (Math.Abs(sig.TrackY - train.CanvasY) > tolerance) continue;
            if (movingRight  && !sig.FacesRight) continue;
            if (!movingRight &&  sig.FacesRight) continue;

            if (movingRight)
            {
                if (sig.X <= train.CanvasX || sig.X > train.CanvasX + lookahead) continue;
            }
            else
            {
                if (sig.X >= train.CanvasX || sig.X < train.CanvasX - lookahead) continue;
            }

            bool isGreen = sig.Id switch
            {
                1  => state.IsN1Active,
                2  => state.IsN2Active,
                3  => state.IsN3Active,
                4  => state.IsN4Active,
                5  => state.IsN5Active,
                6  => state.IsN6Active,
                7  => state.IsN7Active,
                8  => state.IsN8Active,
                9  => state.IsN9Active,
                10 => state.IsN10Active,
                11 => state.IsN11Active,
                12 => state.IsN12Active,
                _  => true
            };

            if (!isGreen) return true;
        }
        return false;
    }

    private static bool StopsAtPlatformFor(TrainType type) => type switch
    {
        TrainType.Passenger => true,
        TrainType.Express   => Rng.NextDouble() < 0.20,
        TrainType.FixTrain    => false,
        _                   => false
    };

    private static double GetSpeed(TrainType t) => t switch
    {
        TrainType.Express   => 9.0,
        TrainType.FixTrain    => 7.0,
        TrainType.Passenger => 6.0,
        _                   => 6.0
    };

    private static string TypePrefix(TrainType t) => t switch
    {
        TrainType.Express   => "EC",
        TrainType.FixTrain    => "Op",
        TrainType.Passenger => "Os",
        _                   => "Os"
    };
}
