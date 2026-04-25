using System.ComponentModel;

namespace ZeleznicnaStanica.Interfaces.Services;

public interface IStationService : INotifyPropertyChanged
{
    bool IsConnected { get; }
    string ConnectionStatus { get; }

    bool IsV1Switched { get; }
    bool IsV2Switched { get; }
    bool IsV3Switched { get; }
    bool IsV4Switched { get; }
    bool IsV5Switched { get; }
    bool IsV6Switched { get; }
    bool IsV7Switched { get; }
    bool IsV8Switched { get; }
    
    void Connect();
    void Disconnect();
}