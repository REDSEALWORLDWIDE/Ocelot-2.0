using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TU75MinecraftTool.Models;

namespace TU75MinecraftTool.Services
{
    public static class ProfileLoader
    {
        public static List<TuProfile> LoadProfiles(string directory)
        {
            var profiles = new List<TuProfile>();
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

            foreach (string file in Directory.GetFiles(directory, "*.profile"))
            {
                try
                {
                    profiles.Add(LoadProfile(file));
                }
                catch
                {
                    // Keep loading other profiles. Bad profiles should not kill the whole tool.
                }
            }

            return profiles;
        }

        public static TuProfile LoadProfile(string file)
        {
            var profile = new TuProfile();
            foreach (string raw in File.ReadAllLines(file))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;

                int equals = line.IndexOf('=');
                if (equals <= 0) continue;

                string key = line.Substring(0, equals).Trim();
                string value = line.Substring(equals + 1).Trim();

                switch (key.ToLowerInvariant())
                {
                    case "name": profile.Name = value; break;
                    case "titleupdate": profile.TitleUpdate = value; break;
                    case "gametitle": profile.GameTitle = value; break;
                    case "titleid": profile.TitleId = value; break;
                    case "executablename": profile.ExecutableName = value; break;
                    case "notes": profile.Notes = value; break;
                    default:
                        if (key.StartsWith("offset.", StringComparison.OrdinalIgnoreCase))
                            profile.Offsets.Add(ParseOffset(key.Substring(7), value));
                        break;
                }
            }

            if (string.IsNullOrWhiteSpace(profile.Name))
                profile.Name = Path.GetFileNameWithoutExtension(file);

            return profile;
        }

        private static OffsetEntry ParseOffset(string offsetName, string value)
        {
            // Format: AddressHex|DataType|Notes
            string[] parts = value.Split(new[] { '|' }, 3);
            return new OffsetEntry
            {
                Key = offsetName,
                AddressHex = parts.Length > 0 ? parts[0].Trim() : "0x00000000",
                DataType = parts.Length > 1 ? parts[1].Trim() : "bytes",
                Notes = parts.Length > 2 ? parts[2].Trim() : ""
            };
        }

        public static uint ParseHexAddress(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Address is blank.");
            text = text.Trim();
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) text = text.Substring(2);
            return uint.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }
    }
}
