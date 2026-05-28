Ocelot Complete Overhaul Build
==============================

This build focuses on making the Ocelot TU75 tool easier to use and cleaner to navigate.

Major GUI changes:
- Full tabbed interface: Connect, Presets, Memory / Hex, Console / Log.
- Larger top-left Ocelot title header with framed logo.
- Light Mode / Dark Mode selector in the top-right corner.
- Cleaner sidebar with quick actions.
- Quick Mock Connect button for safe UI testing.
- Bigger preset information viewer before applying a preset.
- Reload Presets button.
- Copy Log and Clear Log buttons.
- Status badge that changes between Offline, Host Only, and Connected.

Functional patches:
- Manual memory writes now require the host/offline confirmation box.
- Presets still obey hostonly, offlineonly, and requiremocktransport flags.
- Preset Builder folder is created if missing.
- Log copy/clear tools added.
- Blank raw commands are blocked.
- Hex parser now rejects blank input clearly.
- Logo loading no longer locks the image file.
- Project file now includes wildcard profile/preset/asset copying for Visual Studio.

Safety note:
This package is an offline host preset/hex builder. It does not include live TU75 cheat offsets,
Xray bypasses, target scanning, or auto-attack logic. Add only your own verified offline values.

Build:
1. Extract this ZIP.
2. Run BUILD_EXE.bat.
3. Launch bin\TU75MinecraftTool.exe.
4. Start with Quick Mock Connect.
