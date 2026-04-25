using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using ZeleznicnaStanica.Events;
using ZeleznicnaStanica.Interfaces.Services;
using ZeleznicnaStanica.Models;

namespace ZeleznicnaStanica.ViewModels;

public partial class TrackViewModel : ObservableObject, IDisposable
{
    private IStationService _stationService;

    [ObservableProperty] private StationState _stationState = new();

    public ObservableCollection<TrackSegment> TrackSegments { get; } = new();
    public ObservableCollection<Switch> Switches { get; } = new();
    public ObservableCollection<Signal> Signals { get; } = new();
    
    public TrackViewModel(IStationService stationService)
    {
        _stationService = stationService;
        InitializeComponents();
        _stationService.StationStateUpdated += OnStationStateUpdated;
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

    private void OnStationStateUpdated(object sender, StationStateUpdatedEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
            {
                StationState = e.State;
            }
        );
    }

    public void Dispose()
    {
        if (_stationService != null)
        {
            _stationService.StationStateUpdated -= OnStationStateUpdated;
        }
    }
}