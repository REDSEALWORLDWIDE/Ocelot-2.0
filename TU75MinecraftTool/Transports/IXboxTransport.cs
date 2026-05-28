using System;

namespace TU75MinecraftTool.Transports
{
    public interface IXboxTransport : IDisposable
    {
        bool IsConnected { get; }
        string Name { get; }
        void Connect(string host, int port, int timeoutMs);
        string SendCommand(string command);
        byte[] GetMemory(uint address, int length);
        void SetMemory(uint address, byte[] data);
    }
}
