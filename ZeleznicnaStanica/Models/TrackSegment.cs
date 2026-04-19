using CommunityToolkit.Mvvm.ComponentModel;

namespace ZeleznicnaStanica.Models;

public partial class TrackSegment : TrackComponent
{
    public int DetectorId { get; set; } // D1-D12
}