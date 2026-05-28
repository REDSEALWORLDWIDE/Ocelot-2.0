Ocelot GUI title update

This package adds a top-left header/title bar to the WinForms GUI:

- Framed ocelot logo image from the provided plush image
- Big bold standard text label: Ocelot
- Small subtitle: Minecraft Xbox 360 TU75 Tool

The logo file is stored here:
TU75MinecraftTool\Assets\OcelotLogo.png

Build normally with BUILD_EXE.bat. The build script copies Assets into bin\Assets so the executable can load the image at runtime.
