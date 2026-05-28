$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
$candidates = @(
  "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
  "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
)
$csc = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $csc) {
  throw "Could not find .NET Framework C# compiler. Install .NET Framework 4.8 Developer Pack or Visual Studio Build Tools."
}
New-Item -ItemType Directory -Force -Path "bin" | Out-Null
$sources = @(
  "TU75MinecraftTool\Program.cs",
  "TU75MinecraftTool\MainForm.cs",
  "TU75MinecraftTool\PresetBuilderForm.cs",
  "TU75MinecraftTool\Models\OffsetEntry.cs",
  "TU75MinecraftTool\Models\TuProfile.cs",
  "TU75MinecraftTool\Models\PatchPreset.cs",
  "TU75MinecraftTool\Services\ProfileLoader.cs",
  "TU75MinecraftTool\Services\PresetLoader.cs",
  "TU75MinecraftTool\Transports\IXboxTransport.cs",
  "TU75MinecraftTool\Transports\MockTransport.cs",
  "TU75MinecraftTool\Transports\XbdmTransport.cs",
  "TU75MinecraftTool\Properties\AssemblyInfo.cs"
)
& $csc /target:winexe /platform:x86 /optimize+ /out:"bin\TU75MinecraftTool.exe" /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll $sources
if ($LASTEXITCODE -ne 0) { throw "Build failed." }
Copy-Item -Path "TU75MinecraftTool\Profiles" -Destination "bin\Profiles" -Recurse -Force
Copy-Item -Path "TU75MinecraftTool\Presets" -Destination "bin\Presets" -Recurse -Force
Copy-Item -Path "TU75MinecraftTool\Assets" -Destination "bin\Assets" -Recurse -Force
Write-Host "Built clean executable: $PSScriptRoot\bin\TU75MinecraftTool.exe"
