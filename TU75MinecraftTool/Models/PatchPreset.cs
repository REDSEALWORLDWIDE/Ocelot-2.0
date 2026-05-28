using System.Collections.Generic;

namespace TU75MinecraftTool.Models
{
    public sealed class PatchPreset
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool OfflineOnly { get; set; }
        public bool Disabled { get; set; }
        public bool HostOnly { get; set; }
        public bool RequireMockTransport { get; set; }
        public string FileName { get; set; }
        public List<PatchOperation> Operations { get; private set; }

        public PatchPreset()
        {
            Operations = new List<PatchOperation>();
        }

        public override string ToString()
        {
            string text = Name;
            if (OfflineOnly) text += " [Offline Only]";
            if (HostOnly) text += " [Host Only]";
            if (RequireMockTransport) text += " [Mock Safe]";
            return text;
        }
    }

    public sealed class PatchOperation
    {
        public string Kind { get; set; }       // read, write, command
        public string Target { get; set; }     // offset key, raw hex address, or command text
        public string Value { get; set; }      // hex bytes for write, byte length for read
        public string Notes { get; set; }

        public override string ToString()
        {
            return string.Format("{0}: {1} {2}", Kind, Target, Value);
        }
    }
}
