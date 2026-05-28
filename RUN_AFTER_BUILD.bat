@echo off
cd /d "%~dp0"
if not exist "bin\TU75MinecraftTool.exe" (
  echo EXE not found. Run BUILD_EXE.bat first.
  pause
  exit /b 1
)
start "" "bin\TU75MinecraftTool.exe"
