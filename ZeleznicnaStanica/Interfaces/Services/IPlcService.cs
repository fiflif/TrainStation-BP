namespace ZeleznicnaStanica.Interfaces.Services;

public interface IPlcService
{
    bool IsConnected { get; }
    
    void Connect();
    void Disconnect();
    bool ReadOutput(int byteAddress, int bitAddress);
    void WriteInput(int byteAddress, int bitAddress, bool value);
}