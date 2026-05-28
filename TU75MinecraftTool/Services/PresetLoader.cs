using System;
using System.Collections.Generic;
using System.IO;
using TU75MinecraftTool.Models;

namespace TU75MinecraftTool.Services
{
    public static class PresetLoader
    {
        public static List<PatchPreset> LoadPresets(string directory)
        {
            var presets = new List<PatchPreset>();
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

            var files = new List<string>();
            files.AddRange(Directory.GetFiles(directory, "*.preset"));

            foreach (string file in files)
            {
                try
                {
                    PatchPreset preset = LoadPreset(file);
                    if (!preset.Disabled) presets.Add(preset);
                }
                catch
                {
                    // A bad preset should not prevent the tool from opening.
                }
            }

            return presets;
        }

        public static PatchPreset LoadPreset(string file)
        {
            var preset = new PatchPreset();
            preset.FileName = Path.GetFileName(file);
            preset.Disabled = false;

            foreach (string raw in File.ReadAllLines(file))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;

                int equals = line.IndexOf('=');
                if (equals <= 0) continue;

                string key = line.Substring(0, equals).Trim();
                string value = line.Substring(equals + 1).Trim();
                string low = key.ToLowerInvariant();

                if (low == "name") preset.Name = value;
                else if (low == "description") preset.Description = value;
                else if (low == "offlineonly") preset.OfflineOnly = IsTrue(value);
                else if (low == "disabled") preset.Disabled = IsTrue(value);
                else if (low == "hostonly") preset.HostOnly = IsTrue(value);
                else if (low == "requiremocktransport") preset.RequireMockTransport = IsTrue(value);
                else if (low.StartsWith("operation.", StringComparison.OrdinalIgnoreCase)) preset.Operations.Add(ParseOperation(value));
            }

            if (string.IsNullOrWhiteSpace(preset.Name)) preset.Name = Path.GetFileNameWithoutExtension(file);
            return preset;
        }

        private static bool IsTrue(string value)
        {
            return value.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                   value == "1" ||
                   value.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }

        private static PatchOperation ParseOperation(string value)
        {
            // Format:
            // read|offsetKeyOr0xAddress|length|notes
            // write|offsetKeyOr0xAddress|hex bytes|notes
            // command|command text||notes
            string[] parts = value.Split(new[] { '|' }, 4);
            return new PatchOperation
            {
                Kind = parts.Length > 0 ? parts[0].Trim().ToLowerInvariant() : "",
                Target = parts.Length > 1 ? parts[1].Trim() : "",
                Value = parts.Length > 2 ? parts[2].Trim() : "",
                Notes = parts.Length > 3 ? parts[3].Trim() : ""
            };
        }
    }
}
