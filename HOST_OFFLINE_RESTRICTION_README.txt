TU75 Minecraft Tool - Host/Offline Restricted Demo Presets

What changed:
- The five requested presets are enabled in the dropdown.
- They are tagged offlineonly=true, hostonly=true, and requiremocktransport=true.
- The MainForm UI now has a checkbox: "I am the host / offline test only".
- A preset will not run unless that checkbox is enabled.
- These requested presets are also locked to Mock / No Console mode, so they do not run against a live console.

Included enabled demo presets:
- Jump Height Changer
- Speed Changer
- Fly / Gravity Test
- Xray / Render Test
- Combat Range / Kill Aura Placeholder

Safety/limits:
- No live TU75 memory offsets are included.
- No ready-to-use cheat hex bytes are included.
- No Xray bypass, entity scan, auto-attack, or kill aura logic is included.
- These are UI/testing demo presets only.

How to use:
1. Run BUILD_EXE.bat.
2. Open bin\TU75MinecraftTool.exe.
3. Select Mock / No Console.
4. Click Connect.
5. Check "I am the host / offline test only".
6. Select one of the HOST/OFFLINE ENABLED DEMO presets.
7. Click Apply Selected Preset.

If you later create your own legitimate private/offline presets, keep the hostonly=true and offlineonly=true fields so the UI continues to gate them.
