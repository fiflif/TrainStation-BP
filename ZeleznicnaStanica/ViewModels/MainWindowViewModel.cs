using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ZeleznicnaStanica.Interfaces.Services;
using ZeleznicnaStanica.Models;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ZeleznicnaStanica.ViewModels
{
    public partial class MainWindowViewModel :  ObservableObject
    {
        private readonly IPlcService _plcService;

        public ObservableCollection<TrackSegment> TrackSegments { get; } = new();
        public ObservableCollection<Switch> Switches { get; } = new();
        public ObservableCollection<Signal> Signals { get; } = new();

        [ObservableProperty]
        private bool _isConnected;
        
        [ObservableProperty]
        private string _connectionStatus = "Disconnected";
        
        public MainWindowViewModel(IPlcService plcService)
        {
            _plcService = plcService;
            InitializeComponents();
        }

        [RelayCommand]
        private void ToggleConnection()
        {
            try
            {
                if (_isConnected)
                {
                    _plcService.Disconnect();
                    IsConnected = false;
                    ConnectionStatus = "Disconnected";
                }
                else
                {
                    _plcService.Connect();
                    IsConnected = true;
                    ConnectionStatus = "Connected";
                }
            }
            catch (Exception ex)
            {
                IsConnected = false;
                ConnectionStatus = $"Error: {ex.Message}";
            }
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
}