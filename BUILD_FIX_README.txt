BUILD FIX INCLUDED

This package fixes CS0246: PatchPreset could not be found.

Cause:
The previous BUILD_EXE.bat and BUILD_EXE_POWERSHELL.ps1 compiled MainForm.cs but forgot to include:
- TU75MinecraftTool\Models\PatchPreset.cs
- TU75MinecraftTool\Services\PresetLoader.cs

This fixed package includes both source files in both build scripts and also copies the Presets folder into bin after build.

How to build:
1. Extract this ZIP to a normal folder, such as Desktop.
2. Run BUILD_EXE.bat.
3. Open bin\TU75MinecraftTool.exe.

If Windows blocks the batch file, right-click it, choose Properties, then Unblock.
