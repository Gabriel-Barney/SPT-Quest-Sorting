# Remember Quest Sort

A client mod for SPT 4.1.6 that remembers the sort column and direction in **Character → Tasks**. For example, select **Location**, click it again to reverse the order, and the same order returns when you reopen Tasks or restart the game.

## Install or update

1. Download `RememberQuestSort-1.0.1.zip` from the [v1.0.1 release](https://github.com/Gabriel-Barney/SPT-Quest-Sorting/releases/tag/v1.0.1).
2. Close the game and extract the ZIP into the SPT folder containing `EscapeFromTarkov.exe`. Allow it to replace the plugin DLL when updating.
3. Launch SPT and select a column in **Character → Tasks**.

For Fika, install the mod on each player's client that wants this behavior. The sort preference is local to that installation. A dedicated server or headless host requires no setup.

## Reset the preference

Close the game and clear the `LastSort` value in `BepInEx/config/local.spt.rememberquestsort.cfg`. The game will use its usual order until you select a column again.

## Build from source

On Windows, install the .NET SDK and run this from the repository root in PowerShell, using your own SPT 4.1.6 installation path.

```powershell
.\Build.ps1 -SptRoot 'D:\SPT 4.1.6'
```

The script compiles against the assemblies in that installation and writes the installable ZIP to the repository root.

## Verification

The packaged v1.0.1 plugin was tested outside the game for all six columns in both directions, saving and restoring preferences, repeated restores, and fallback for malformed settings. Live solo and Fika sessions remain untested.
