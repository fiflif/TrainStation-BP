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

        public PlcService()
        {
            _plc = new S7ProSimClass();
        }

        // Problem to explain in BP Connect method sets PLCSim into single scan mode on default
        
        public void Connect()
        {
            try
            {
                _plc.Connect();

                // S7ProSim connects to the COM object even when PLCSim isn't running,
                // so we verify the actual PLC state before declaring success
                string state = _plc.GetState();
                if (!state.Trim().ToLower().Contains("run"))
                {
                    _plc.Disconnect();
                    _isConnected = false;
                    throw new InvalidOperationException($"PLCSim is not running (state: {state}). Start the simulation first.");
                }
                
                _plc.SetScanMode(ScanModeConstants.ContinuousScan);
                _isConnected = true;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _isConnected = false;
                throw new InvalidOperationException($"Connection failed: {ex.Message}", ex);
            }
        }

        public void Disconnect()
        {
            try
            {
                _plc.Disconnect();
                _isConnected = false;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Disconnect failed: {ex.Message}", ex);
            }
        }

        public bool ReadOutput(int byteAddress, int bitAddress)
        {
            if (!_isConnected)
                throw new InvalidOperationException("Cannot read: PLC is not connected.");
            try
            {
                object value = false;
                _plc.ReadOutputPoint(byteAddress, bitAddress,
                    PointDataTypeConstants.S7_Bit, ref value);
                return (bool)value;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Read failed at Q{byteAddress}.{bitAddress}: {ex.Message}", ex);
            }
        }
        
        public void WriteInput(int byteAddress, int bitAddress, bool value)
        {
            if (!_isConnected)
                throw new InvalidOperationException("Cannot write: PLC is not connected.");
            try
            {
                object val = value;
                _plc.WriteInputPoint(byteAddress, bitAddress, ref val);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Write failed at I{byteAddress}.{bitAddress}: {ex.Message}", ex);
            }
        }
    }
}