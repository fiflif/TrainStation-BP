using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ZeleznicnaStanica.Interfaces.Services;
using ZeleznicnaStanica.Models;
using ZeleznicnaStanica.Services;

namespace ZeleznicnaStanica.ViewModels;

public partial class ControlPanelViewModel : ObservableObject
{
    private readonly IStationService _stationService;
    private readonly ITrainService   _trainService;
    private readonly IPlcService     _plcService;

    public static IEnumerable<TrainType>      TrainTypes      => Enum.GetValues<TrainType>();
    public static IEnumerable<TrainDirection> TrainDirections => Enum.GetValues<TrainDirection>();

    // ── PLC connection ────────────────────────────────────────────────────────
    [ObservableProperty] private bool   _isConnected      = false;
    [ObservableProperty] private string _connectionStatus = "Disconnected";

    // ── Train spawn controls ──────────────────────────────────────────────────
    [ObservableProperty] private TrainType      _selectedType      = TrainType.Passenger;
    [ObservableProperty] private TrainDirection _selectedDirection = TrainDirection.RightToLeft;
    [ObservableProperty] private string         _manualOrigin      = "Bratislava";
    [ObservableProperty] private string         _manualDestination = "Trnava";
    [ObservableProperty] private bool           _autoMode          = false;

    // ── Switch states (%Q1.4–%Q2.3) ──────────────────────────────────────────
    [ObservableProperty] private bool _isV1On = false;
    [ObservableProperty] private bool _isV2On = false;
    [ObservableProperty] private bool _isV3On = false;
    [ObservableProperty] private bool _isV4On = false;
    [ObservableProperty] private bool _isV5On = false;
    [ObservableProperty] private bool _isV6On = false;
    [ObservableProperty] private bool _isV7On = false;
    [ObservableProperty] private bool _isV8On = false;

    // ── Occupancy (%Q2.4–%Q3.7) ──────────────────────────────────────────────
    [ObservableProperty] private bool _isLT1Occupied        = false; // D1
    [ObservableProperty] private bool _isT1PlatformOccupied = false; // D4 OR D8
    [ObservableProperty] private bool _isRT1Occupied        = false; // D11
    [ObservableProperty] private bool _isLT2Occupied        = false; // D2
    [ObservableProperty] private bool _isT2PlatformOccupied = false; // D5 OR D9
    [ObservableProperty] private bool _isRT2Occupied        = false; // D12
    [ObservableProperty] private bool _isT3Occupied         = false; // D3 OR D7
    [ObservableProperty] private bool _isT4Occupied         = false; // D6 OR D10

    public ObservableCollection<TrainModel>   Trains        => _trainService.Trains;
    public ObservableCollection<PendingTrain> PendingTrains => _trainService.PendingTrains;

    public ControlPanelViewModel(IStationService stationService, ITrainService trainService, IPlcService plcService)
    {
        _stationService = stationService;
        _trainService   = trainService;
        _plcService     = plcService;
        _stationService.StationStateUpdated += OnStationStateUpdated;
    }

    private void OnStationStateUpdated(object? sender, Events.StationStateUpdatedEventArgs e)
    {
        IsConnected      = _stationService.IsConnected;
        ConnectionStatus = _stationService.ConnectionStatus;

        IsV1On = e.State.IsV1Switched; IsV2On = e.State.IsV2Switched;
        IsV3On = e.State.IsV3Switched; IsV4On = e.State.IsV4Switched;
        IsV5On = e.State.IsV5Switched; IsV6On = e.State.IsV6Switched;
        IsV7On = e.State.IsV7Switched; IsV8On = e.State.IsV8Switched;

        IsLT1Occupied        = e.State.IsD1Occupied;
        IsT1PlatformOccupied = e.State.IsD4Occupied || e.State.IsD8Occupied;
        IsRT1Occupied        = e.State.IsD11Occupied;
        IsLT2Occupied        = e.State.IsD2Occupied;
        IsT2PlatformOccupied = e.State.IsD5Occupied || e.State.IsD9Occupied;
        IsRT2Occupied        = e.State.IsD12Occupied;
        IsT3Occupied         = e.State.IsD3Occupied || e.State.IsD7Occupied;
        IsT4Occupied         = e.State.IsD6Occupied || e.State.IsD10Occupied;
    }

    [RelayCommand]
    private void ToggleConnection()
    {
        if (_stationService.IsConnected) _stationService.Disconnect();
        else _stationService.Connect();
        IsConnected      = _stationService.IsConnected;
        ConnectionStatus = _stationService.ConnectionStatus;
    }

    [RelayCommand]
    private void SpawnTrain()
        => _trainService.SpawnTrain(SelectedType, SelectedDirection, ManualOrigin, ManualDestination);

    [RelayCommand]
    private void ClearTrains() => _trainService.RemoveAll();

    partial void OnAutoModeChanged(bool value) => _trainService.AutoMode = value;

    [RelayCommand] private void ToggleV1() => WriteSwitch(1, 4, !IsV1On);
    [RelayCommand] private void ToggleV2() => WriteSwitch(1, 5, !IsV2On);
    [RelayCommand] private void ToggleV3() => WriteSwitch(1, 6, !IsV3On);
    [RelayCommand] private void ToggleV4() => WriteSwitch(1, 7, !IsV4On);
    [RelayCommand] private void ToggleV5() => WriteSwitch(2, 0, !IsV5On);
    [RelayCommand] private void ToggleV6() => WriteSwitch(2, 1, !IsV6On);
    [RelayCommand] private void ToggleV7() => WriteSwitch(2, 2, !IsV7On);
    [RelayCommand] private void ToggleV8() => WriteSwitch(2, 3, !IsV8On);

    private void WriteSwitch(int byteAddr, int bitAddr, bool value)
    {
        if (!_plcService.IsConnected) return;
        try { _plcService.WriteInput(byteAddr, bitAddr, value); }
        catch { /* swallow */ }
    }
}
