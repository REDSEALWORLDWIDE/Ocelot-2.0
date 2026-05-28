@echo off
setlocal
cd /d "%~dp0"

set CSC64=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set CSC32=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe

if exist "%CSC64%" (
  set CSC=%CSC64%
) else if exist "%CSC32%" (
  set CSC=%CSC32%
) else (
  echo Could not find .NET Framework C# compiler.
  echo Install .NET Framework 4.8 Developer Pack or Visual Studio Build Tools, then run this again.
  pause
  exit /b 1
)

if not exist "bin" mkdir "bin"

"%CSC%" /target:winexe /platform:x86 /optimize+ /out:"bin\TU75MinecraftTool.exe" /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "TU75MinecraftTool\Program.cs" "TU75MinecraftTool\MainForm.cs" "TU75MinecraftTool\PresetBuilderForm.cs" "TU75MinecraftTool\Models\OffsetEntry.cs" "TU75MinecraftTool\Models\TuProfile.cs" "TU75MinecraftTool\Models\PatchPreset.cs" "TU75MinecraftTool\Services\ProfileLoader.cs" "TU75MinecraftTool\Services\PresetLoader.cs" "TU75MinecraftTool\Transports\IXboxTransport.cs" "TU75MinecraftTool\Transports\MockTransport.cs" "TU75MinecraftTool\Transports\XbdmTransport.cs" "TU75MinecraftTool\Properties\AssemblyInfo.cs"

if errorlevel 1 (
  echo Build failed.
  pause
  exit /b 1
)

xcopy /E /I /Y "TU75MinecraftTool\Profiles" "bin\Profiles" >nul
xcopy /E /I /Y "TU75MinecraftTool\Presets" "bin\Presets" >nul
xcopy /E /I /Y "TU75MinecraftTool\Assets" "bin\Assets" >nul

echo.
echo Built clean executable:
echo %CD%\bin\TU75MinecraftTool.exe
echo.
echo Start with Mock / No Console first. Active presets are host/offline gated and do not include live cheat offsets.
pause
