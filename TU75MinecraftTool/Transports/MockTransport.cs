using System;
using System.Text;

namespace TU75MinecraftTool.Transports
{
    public sealed class MockTransport : IXboxTransport
    {
        public bool IsConnected { get; private set; }
        public string Name { get { return "Mock / No Console"; } }

        public void Connect(string host, int port, int timeoutMs)
        {
            IsConnected = true;
        }

        public string SendCommand(string command)
        {
            return "MOCK OK: " + command;
        }

        public byte[] GetMemory(uint address, int length)
        {
            var data = new byte[length];
            for (int i = 0; i < data.Length; i++) data[i] = (byte)((address + i) & 0xFF);
            return data;
        }

        public void SetMemory(uint address, byte[] data)
        {
        }

        public void Dispose()
        {
            IsConnected = false;
        }
    }
}
