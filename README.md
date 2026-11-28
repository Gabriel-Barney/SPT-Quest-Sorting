# Remember Quest Sort

> **AI development disclaimer**
> AI tools assisted in the development of this mod. Live testing in solo SPT and Fika is still pending.

A client mod for SPT 4.1.6 that remembers the sort column and direction in **Character → Tasks**. For example, select **Location**, click it again to reverse the order, and the same order returns when you reopen Tasks or restart the game.

## Install or update

1. Download `RememberQuestSort-1.0.1.zip` from the [v1.0.1 release](https://github.com/Gabriel-Barney/SPT-Quest-Sorting/releases/tag/v1.0.1).
2. Close the game and extract the ZIP into the SPT folder containing `EscapeFromTarkov.exe`. Allow it to replace the plugin DLL when updating.
3. Launch SPT and select a column in **Character → Tasks**.

### Fika players and co-op hosts

1. On each PC where someone wants remembered sorting, close the game and open the SPT folder that player uses to launch Tarkov. If you host raids while playing, use your own game folder too.
2. Extract the release ZIP into that folder. Check that the DLL is at `BepInEx/plugins/RememberQuestSort/RememberQuestSort.dll`, directly under the game's existing `BepInEx` folder.
3. Launch the game, open **Character → Tasks**, and click **Location**. Switch to another tab and reopen **Tasks**. The Location header should show the same arrow and the list should keep its order. Each player can choose a different sort.

### Fika headless hosts

**Only the player client needs the mod.** Each player who wants remembered sorting installs it in their own game folder. The dedicated Fika headless host and the SPT backend require no installation. Installing the mod only on the headless host has no effect on players' Tasks menus.

If you play and run a separate headless instance on the same PC, extract the ZIP only into the copy you launch to play.

If your setup shares a single game folder, install the ZIP there once. The plugin skips initialization when Unity starts in batch mode. For more about plugin placement, see [Project Fika's headless mod guide](https://wiki.project-fika.com/faqandguides/headless-client-faq-and-common-issues/guidance-on-which-mods-should-be-used-on-the-headless-client).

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
