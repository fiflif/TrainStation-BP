using System;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using ZeleznicnaStanica.Events;
using ZeleznicnaStanica.Interfaces.Services;
using ZeleznicnaStanica.Models;

namespace ZeleznicnaStanica.ViewModels;

public partial class TrackViewModel : ObservableObject, IDisposable
{
    private readonly IStationService _stationService;
    private readonly ITrainService   _trainService;
    private readonly DispatcherTimer _animTimer;

    // PLC state — drives switch/signal visuals
    [ObservableProperty] private StationState _stationState = new();

    // Trains exposed for the Canvas ItemsControl in TrackView
    public System.Collections.ObjectModel.ObservableCollection<TrainModel> Trains
        => _trainService.Trains;

    public TrackViewModel(IStationService stationService, ITrainService trainService)
    {
        _stationService = stationService;
        _trainService   = trainService;

        _stationService.StationStateUpdated += OnStationStateUpdated;

        _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _animTimer.Tick += OnAnimTick;
        _animTimer.Start();
    }

    private void OnStationStateUpdated(object? sender, StationStateUpdatedEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() => StationState = e.State);
    }

    private void OnAnimTick(object? sender, EventArgs e)
    {
        // AutoMode is owned by ControlPanelViewModel which writes it directly
        // to TrainService — nothing to sync here
        _trainService.Tick(StationState);
    }

    public void Dispose()
    {
        _animTimer.Stop();
        _stationService.StationStateUpdated -= OnStationStateUpdated;
    }
}