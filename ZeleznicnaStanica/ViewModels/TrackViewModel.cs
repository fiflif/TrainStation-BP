using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ZeleznicnaStanica.Models;

namespace ZeleznicnaStanica.ViewModels;

public class TrackViewModel : ObservableObject
{
    public ObservableCollection<TrackSegment> TrackSegments { get; } = new();
    public ObservableCollection<Switch> Switches { get; } = new();
    public ObservableCollection<Signal> Signals { get; } = new();

    public TrackViewModel()
    {
        InitializeComponents();
    }
    
    private void InitializeComponents()
    {
        for (int i = 1; i <= 12; i++)
            TrackSegments.Add(new TrackSegment { Name = $"D{i}", DetectorId = i });

        for (int i = 1; i <= 8; i++)
            Switches.Add(new Switch { Name = $"V{i}" });

        for (int i = 1; i <= 12; i++)
            Signals.Add(new Signal { Name = $"N{i}" });
    }
}