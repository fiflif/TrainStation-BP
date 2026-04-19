using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ZeleznicnaStanica.Models
{
    public abstract partial class TrackComponent : ObservableObject
    {
        public required string Name { get; set; }
        
        [ObservableProperty]
        private bool _isOccupied;
    }
}
