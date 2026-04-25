using ZeleznicnaStanica.Events;

namespace ZeleznicnaStanica.Interfaces.Services;

public interface IStationService
{
    event EventHandler<StationStateUpdatedEventArgs> StationStateUpdated; 
    bool IsConnected { get; }
    string ConnectionStatus { get; }
    
    void Connect();
    void Disconnect();
}