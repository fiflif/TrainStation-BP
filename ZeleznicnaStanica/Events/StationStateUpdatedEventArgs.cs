using ZeleznicnaStanica.Models;

namespace ZeleznicnaStanica.Events;

public class StationStateUpdatedEventArgs : EventArgs
{
    public readonly StationState State;
    public StationStateUpdatedEventArgs(StationState state)
    {
        State = state;
    }
}