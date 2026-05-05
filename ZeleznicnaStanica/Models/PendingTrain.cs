using CommunityToolkit.Mvvm.ComponentModel;
using ZeleznicnaStanica.Models;

namespace ZeleznicnaStanica.Models;

public partial class PendingTrain : ObservableObject
{
    public string         DisplayName     { get; }
    public TrainType      Type            { get; }
    public TrainDirection Direction       { get; }
    public string         Origin          { get; }
    public string         Destination     { get; }
    public bool           StopsAtPlatform { get; }
    
    public string Objective => Type == TrainType.FixTrain ? "Oprava" :
        !StopsAtPlatform ? "Priechod" :
        Direction == TrainDirection.RightToLeft ? "Nástupište 1" : "Nástupište 2";

    [ObservableProperty] private int _countdownTicks;

    partial void OnCountdownTicksChanged(int value)
        => OnPropertyChanged(nameof(CountdownLabel));

    public string CountdownLabel => _countdownTicks <= 0
        ? "Príchod..."
        : $"Príchod za {_countdownTicks / 20}s";

    public PendingTrain(string displayName, TrainType type, TrainDirection dir,
        string origin, string destination, bool stopsAtPlatform, int countdownTicks)
    {
        DisplayName     = displayName;
        Type            = type;
        Direction       = dir;
        Origin          = origin;
        Destination     = destination;
        StopsAtPlatform = stopsAtPlatform;
        _countdownTicks = countdownTicks;
    }
}