using CommunityToolkit.Mvvm.ComponentModel;

namespace ZeleznicnaStanica.Models;

public partial class StationState() : ObservableObject
{
    // V1_POS–V8_POS: Q1.4–Q2.3
    [ObservableProperty] private bool _isV1Switched = false;
    [ObservableProperty] private bool _isV2Switched = false;
    [ObservableProperty] private bool _isV3Switched = false;
    [ObservableProperty] private bool _isV4Switched = false;
    [ObservableProperty] private bool _isV5Switched = false; 
    [ObservableProperty] private bool _isV6Switched = false; 
    [ObservableProperty] private bool _isV7Switched = false; 
    [ObservableProperty] private bool _isV8Switched = false; 
    
    public StationState(bool isV1Switched, bool isV2Switched, bool isV3Switched, bool isV4Switched, bool isV5Switched, bool isV6Switched, bool isV7Switched, bool isV8Switched) : this()
    {
        _isV1Switched = isV1Switched;
        _isV2Switched = isV2Switched;
        _isV3Switched = isV3Switched;
        _isV4Switched = isV4Switched;
        _isV5Switched = isV5Switched;
        _isV6Switched = isV6Switched;
        _isV7Switched = isV7Switched;
        _isV8Switched = isV8Switched;
    }
}