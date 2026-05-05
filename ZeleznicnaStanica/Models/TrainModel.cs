using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ZeleznicnaStanica.Models;

public partial class TrainModel : ObservableObject
{
    public Guid          Id          { get; } = Guid.NewGuid();
    public string        DisplayName { get; }
    public TrainType     Type        { get; }
    public TrainDirection Direction  { get; }
    public string        Origin      { get; }
    public string        Destination { get; }

    /// <summary>
    /// Computed display objective shown in arrivals board.
    /// </summary>
    public string Objective => Type == TrainType.FixTrain ? "Oprava" :
                               !StopsAtPlatform ? "Priechod" :
                               Direction == TrainDirection.RightToLeft ? "Nástupište 1" : "Nástupište 2";

    /// <summary>
    /// Display hint only — shown in arrivals board.
    /// No effect on actual movement; PLC + switches decide the real route.
    /// </summary>
    public bool StopsAtPlatform { get; init; }

    [ObservableProperty] private TrainStatus _status = TrainStatus.Approaching;
    [ObservableProperty] private double      _canvasX;
    [ObservableProperty] private double      _canvasY;
    [ObservableProperty] private double      _width;
    [ObservableProperty] private string      _color = "#4488ff";

    /// <summary>
    /// Waypoints built dynamically segment by segment as the train reaches each junction.
    /// The train has no knowledge of the full route ahead — only the next immediate segment
    /// is ever known, decided at each switch node using live switch state.
    /// </summary>
    public List<(double X, double Y)> Waypoints     { get; set; } = new();
    public int                        WaypointIndex { get; set; } = 0;

    public HashSet<int> ActiveDetectors { get; } = new();
    public int          DwellTicks      { get; set; } = 0;

    public TrainModel(string displayName, TrainType type, TrainDirection direction,
                      string origin, string destination, bool stopsAtPlatform)
    {
        DisplayName     = displayName;
        Type            = type;
        Direction       = direction;
        Origin          = origin;
        Destination     = destination;
        StopsAtPlatform = stopsAtPlatform;

        (Width, Color) = type switch
        {
            TrainType.Express   => (120.0, "#ff6644"),
            TrainType.FixTrain    => (110.0, "#cc44cc"),
            TrainType.Passenger => (100.0, "#4488ff"),
            _                   => (100.0, "#4488ff")
        };
    }
}
