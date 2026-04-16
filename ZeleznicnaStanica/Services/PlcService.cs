using S7PROSIMLib;
using System;
using ZeleznicnaStanica.Interfaces.Services;

namespace ZeleznicnaStanica.Services
{
    public class PlcService : IPlcService
    {
        private S7ProSimClass _plc;
        private bool _isConnected;

        public bool IsConnected => _isConnected;
        public event Action<string>? OnError;
        public event Action<bool>? OnConnectionChanged;

        public PlcService()
        {
            _plc = new S7ProSimClass();
        }

        public void Connect()
        {
            try
            {
                _plc.Connect();
                _isConnected = true;
                OnConnectionChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                _isConnected = false;
                OnError?.Invoke($"Connection failed: {ex.Message}");
                OnConnectionChanged?.Invoke(false);
            }
        }

        public void Disconnect()
        {
            try
            {
                _plc.Disconnect();
                _isConnected = false;
                OnConnectionChanged?.Invoke(false);
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Disconnect failed: {ex.Message}");
            }
        }

        public bool ReadOutput(int byteAddress, int bitAddress)
        {
            if (!_isConnected) return false;
            try
            {
                object value = false;
                _plc.ReadOutputPoint(byteAddress, bitAddress,
                    PointDataTypeConstants.S7_Bit, ref value);
                return (bool)value;
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Read failed: {ex.Message}");
                return false;
            }
        }

        public void WriteInput(int byteAddress, int bitAddress, bool value)
        {
            if (!_isConnected) return;
            try
            {
                object val = value;
                _plc.WriteInputPoint(byteAddress, bitAddress, ref val);
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Write failed: {ex.Message}");
            }
        }
    }
}