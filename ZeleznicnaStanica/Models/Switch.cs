using CommunityToolkit.Mvvm.ComponentModel;

namespace ZeleznicnaStanica.Models;

public partial class Switch : TrackComponent
{  
    [ObservableProperty]
    private bool _isReversed;
    [ObservableProperty]
    private bool _isLocked;
}
