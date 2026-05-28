Ocelot Tool - Active Offline Host Preset Builder

This build removes all .preset.disabled files from the package.

Included active presets:
- Jump Height Changer
- Speed Changer
- Fly / Gravity Test
- Xray / Render Test
- Combat Range / Kill Aura Placeholder

Safety/behavior:
- The included requested presets are active in the dropdown.
- They are host/offline gated.
- They require the Mock / No Console transport by default.
- They do not include live TU75 cheat offsets, Xray bypasses, target scanning, auto-attack logic, or ready-made cheat bytes.
- Use Preset Builder / Hex Creator to make your own legal offline host presets from values you personally verify.

Build:
1. Run BUILD_EXE.bat
2. Run bin\TU75MinecraftTool.exe
3. Select Mock / No Console first
4. Check I am the host / offline test only
5. Apply a preset or open the Preset Builder

Xbox Notification Toggle
------------------------
This build adds an "Xbox notifications ON" checkbox to the main GUI.
When enabled, Ocelot attempts to notify the console when connected, when a command is sent, and when a preset starts/finishes.
If the current console plugin does not support notify/xnotify commands, the app logs the failure and continues normally.
