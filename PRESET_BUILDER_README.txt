Ocelot Preset Builder / Hex Creator update
=========================================

Added a pop-out GUI from the main Ocelot window:

  Open Preset Builder / Hex Creator

Features:
- Create new .preset files and save them directly into bin\Presets after building/running.
- Add read/write/command operations without hand-writing the whole preset file.
- Validate and normalize hex bytes.
- Convert plain text to hex and hex back to text using ASCII, UTF-8, or Unicode LE.
- Convert numbers to hex: float32, double64, int32, uint32, int16, uint16, byte.
- Big-endian toggle is enabled by default because Xbox 360 PowerPC values are commonly big-endian.
- Saved presets automatically refresh in the main preset dropdown.

Bug patches included:
- Build scripts now include PresetBuilderForm.cs.
- Project file now includes PresetBuilderForm.cs.
- Hex parsing now tolerates spaces, dashes, commas, newlines, tabs, and 0x prefixes.
- Bad preset files still cannot crash app startup because PresetLoader ignores bad files.
- Preset Builder prevents saving nameless presets and presets with zero operations.
- Duplicate preset names save as _2, _3, etc. instead of overwriting by accident.

Safety defaults:
- New presets default to offlineonly=true, hostonly=true, and requiremocktransport=true.
- Keep requiremocktransport=true until your own legal/offline offsets are verified.
