using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace TU75MinecraftTool.Transports
{
    public sealed class XbdmTransport : IXboxTransport
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private StreamReader _reader;
        private StreamWriter _writer;

        public bool IsConnected { get { return _client != null && _client.Connected; } }
        public string Name { get { return "XBDM TCP"; } }

        public void Connect(string host, int port, int timeoutMs)
        {
            Dispose();
            _client = new TcpClient();
            IAsyncResult ar = _client.BeginConnect(host, port, null, null);
            if (!ar.AsyncWaitHandle.WaitOne(timeoutMs))
                throw new TimeoutException("Connection timed out. Check IP, plugin, firewall, and that the console is reachable.");
            _client.EndConnect(ar);
            _client.ReceiveTimeout = timeoutMs;
            _client.SendTimeout = timeoutMs;
            _stream = _client.GetStream();
            _reader = new StreamReader(_stream, Encoding.ASCII);
            _writer = new StreamWriter(_stream, Encoding.ASCII) { NewLine = "\r\n", AutoFlush = true };

            // XBDM usually sends a greeting line. If no greeting appears, continue and let commands decide.
            if (_stream.DataAvailable) _reader.ReadLine();
        }

        public string SendCommand(string command)
        {
            if (!IsConnected) throw new InvalidOperationException("Not connected.");
            _writer.WriteLine(command);

            var sb = new StringBuilder();
            DateTime stop = DateTime.UtcNow.AddSeconds(3);
            while (DateTime.UtcNow < stop)
            {
                if (!_stream.DataAvailable)
                {
                    System.Threading.Thread.Sleep(25);
                    if (sb.Length > 0) break;
                    continue;
                }
                string line = _reader.ReadLine();
                if (line == null) break;
                sb.AppendLine(line);
                if (line.StartsWith("200", StringComparison.Ordinal) ||
                    line.StartsWith("201", StringComparison.Ordinal) ||
                    line.StartsWith("202", StringComparison.Ordinal) ||
                    line.StartsWith("203", StringComparison.Ordinal) ||
                    line.StartsWith("400", StringComparison.Ordinal) ||
                    line.StartsWith("401", StringComparison.Ordinal) ||
                    line.StartsWith("402", StringComparison.Ordinal) ||
                    line.StartsWith("500", StringComparison.Ordinal))
                    break;
            }
            return sb.ToString().TrimEnd();
        }

        public byte[] GetMemory(uint address, int length)
        {
            // Different XBDM/JRPC plugins return memory in different formats.
            // Keep this method isolated so TU75 profiles can be updated without touching the UI.
            string response = SendCommand(string.Format("getmem addr=0x{0:X8} length=0x{1:X}", address, length));
            return TryParseHexPayload(response, length);
        }

        public void SetMemory(uint address, byte[] data)
        {
            string hex = BitConverter.ToString(data).Replace("-", "");
            SendCommand(string.Format("setmem addr=0x{0:X8} data={1}", address, hex));
        }

        private static byte[] TryParseHexPayload(string response, int expectedLength)
        {
            var cleaned = new StringBuilder();
            foreach (char c in response)
            {
                if ((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'))
                    cleaned.Append(c);
            }
            string hex = cleaned.ToString();
            if (hex.Length < expectedLength * 2)
                return Encoding.ASCII.GetBytes(response);

            int byteCount = Math.Min(expectedLength, hex.Length / 2);
            byte[] bytes = new byte[byteCount];
            for (int i = 0; i < byteCount; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }

        public void Dispose()
        {
            if (_reader != null) _reader.Dispose();
            if (_writer != null) _writer.Dispose();
            if (_stream != null) _stream.Dispose();
            if (_client != null) _client.Close();
            _reader = null;
            _writer = null;
            _stream = null;
            _client = null;
        }
    }
}
