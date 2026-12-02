# Cartography

A Blish HUD module for Guild Wars 2.

## Setup

1. Install Visual Studio 2022 if you don't have it yet. The community version is free: https://visualstudio.microsoft.com/downloads/
1. Download the newest Blish HUD version from the website and extract the zip: https://blishhud.com/
1. Clone this repository or download the source code.
1. Change the `executablePath` in `Cartography/Properties/launchSettings.json` to point to the `Blish HUD.exe` from the extracted Blish HUD zip.
1. Open `Cartography.sln` in Visual Studio.
1. Right-click the solution in the Solution Explorer and select **Restore NuGet Packages** (may not be necessary when using Visual Studio 2022).
1. Start Guild Wars 2.
1. In the Visual Studio menu bar, click the dropdown next to the green arrow and select **gw2**.
1. Press the green arrow to start Blish HUD with the module in debug mode. It will overlay Guild Wars 2.

You can overlay a PowerShell or other window instead of Guild Wars 2, too. But when you don't overlay Guild Wars 2, API keys will not work in Blish HUD because the Guild Wars 2 Mumble Link cannot be accessed by Blish HUD. Overlaying something other than Guild Wars 2 can still be useful for debugging modules.

Additional information for debugging ("Configuring Your Project" can be ignored): https://blishhud.com/docs/modules/overview/debugging

## Project layout

- `Cartography/CartographyModule.cs` — module entry point and lifecycle overrides.
- `Cartography/manifest.json` — module metadata, directories, and API permissions.
- `Cartography/ref/` — textures, audio, and other content loaded through the `ContentsManager`.
