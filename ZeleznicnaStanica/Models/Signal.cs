using CommunityToolkit.Mvvm.ComponentModel;

namespace ZeleznicnaStanica.Models;

public partial class Signal : TrackComponent
{
    [ObservableProperty]
    private bool _isGreen;
}