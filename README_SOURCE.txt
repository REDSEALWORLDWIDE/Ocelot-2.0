TU75 Minecraft Xbox 360 Tool Rebuild Source
===========================================

This is a clean C# WinForms rebuild scaffold. It does not contain decompiled code from the uploaded EXE because the EXE is obfuscated/protected and did not expose usable source or plain TU29/TU75 strings.

What this gives you:
- Visual Studio C# WinForms project targeting .NET Framework 4.8
- TU profile system so TU75 data lives in Profiles/TU75.profile instead of being hardcoded
- Mock transport so the UI can be tested without a console
- XBDM TCP raw command transport skeleton for local/offline console testing
- Read/write hex UI with all address handling isolated behind the selected TU profile

Important:
- TU29 offsets are not automatically compatible with TU75.
- You need verified TU75 offsets for the actual features you want.
- Keep this for local/offline testing. Do not use it for online cheating, DRM bypass, or unauthorized systems.

How to open:
1. Open TU75MinecraftTool/TU75MinecraftTool.csproj in Visual Studio 2019/2022.
2. Restore/retarget to .NET Framework 4.8 if prompted.
3. Build and run.
4. Start with the Mock transport.
5. Edit Profiles/TU75.profile with verified offsets/features.

Where to add features:
- UI: MainForm.cs
- TU data: Profiles/*.profile
- Offset model: Models/OffsetEntry.cs
- Console transport: Transports/XbdmTransport.cs

Why this is not a complete clone:
The uploaded EXE is a compiled, obfuscated .NET assembly. Without the original source code or unobfuscated assembly, there is no safe way to fully reconstruct every button, feature, and TU29 implementation.
