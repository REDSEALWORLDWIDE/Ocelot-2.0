namespace TU75MinecraftTool.Models
{
    public sealed class OffsetEntry
    {
        public string Key { get; set; }
        public string AddressHex { get; set; }
        public string DataType { get; set; }
        public string Notes { get; set; }

        public override string ToString()
        {
            return string.Format("{0} = {1} ({2})", Key, AddressHex, DataType);
        }
    }
}
