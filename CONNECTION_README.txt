TU75 Minecraft Tool - Clean Executable Build Package

This package contains clean C# source plus Windows build scripts that create:

  bin\TU75MinecraftTool.exe

Why the EXE is built on your Windows PC:
The ChatGPT sandbox available for this task does not include a Windows/.NET compiler, so I cannot produce a trustworthy Windows PE executable inside the sandbox. The scripts here compile the clean source directly on your machine using Microsoft's C# compiler.

How to build:
1. Extract this package.
2. Right-click BUILD_EXE.bat and run it.
   - If Windows SmartScreen appears, choose More info > Run anyway only if you trust the local source package.
3. The compiled executable appears at:
   bin\TU75MinecraftTool.exe

How to test connection:
1. Launch bin\TU75MinecraftTool.exe.
2. Leave Transport as Mock / No Console first and press Connect.
3. Switch Transport to XBDM TCP.
4. Enter your console IP.
5. Use port 730 unless your local plugin uses a different port.
6. Press Connect.
7. Try raw command: magic

Important:
- TU75.profile is a placeholder profile. It does not include verified TU75 memory offsets.
- This is a clean connector/test UI. It avoids copying or patching the protected EXE.
- Memory write fields are present for your own verified development/testing values only.
