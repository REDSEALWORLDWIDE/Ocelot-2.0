using System.Collections.Generic;

namespace TU75MinecraftTool.Models
{
    public sealed class TuProfile
    {
        public string Name { get; set; }
        public string TitleUpdate { get; set; }
        public string GameTitle { get; set; }
        public string TitleId { get; set; }
        public string ExecutableName { get; set; }
        public string Notes { get; set; }
        public List<OffsetEntry> Offsets { get; private set; }

        public TuProfile()
        {
            Offsets = new List<OffsetEntry>();
        }

        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(TitleUpdate) ? Name : Name + " / " + TitleUpdate;
        }
    }
}
