TU75 Minecraft Tool - Safe Preset Manager Build
==============================================

This package adds a preset picker to the clean TU75 tool scaffold.

Included presets:
- Connection Ping / Magic Command: sends a harmless XBDM connection test command.
- Mock Safe Write Test: only runs in Mock / No Console mode and proves the preset pipeline works.

Not included:
- No premade cheat/advantage patches.
- No kill aura, multiplayer advantage, or destructive memory edits.
- No real TU75 game offsets.

How to add your own legal/offline testing preset:
1. Open TU75MinecraftTool/Profiles/TU75.profile.
2. Add your verified offset as:
   offset.MyOffsetName=0x00000000|bytes|Your notes
3. Copy Presets/CUSTOM_OFFLINE_PATCH_TEMPLATE.preset.disabled.
4. Rename the copy to something ending in .preset.
5. Replace ExampleOffsetKey with your profile offset key.
6. Replace the bytes with your own verified offline/test bytes.

Preset operation formats:
- command|magic||notes
- read|offsetKeyOr0xAddress|length|notes
- write|offsetKeyOr0xAddress|HEX BYTES|notes

Wrong offsets or wrong TU values can crash the game or console, so test in Mock mode first.
