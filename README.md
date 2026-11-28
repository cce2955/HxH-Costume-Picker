# HxH Costume Picker

A BepInEx IL2CPP plugin for the PC version of Hunter × Hunter Nen × Impact. It adds Hisoka **3A**, Kurapika **2A**, and **2E** for Gon, Killua, and Hisoka to the existing character-select picker. It uses assets present in the game. The combined research plugin displayed both outfit entries and logged all three 2E palettes unlocked on game version 1.4.1.

## Install

1. Set up BepInEx IL2CPP for the game and launch it once to generate the interop assemblies.
2. Close the game and put `HxHCostumePicker.dll` in `BepInEx/plugins`.
3. Open character select and choose **3A** for Hisoka, **2A** for Kurapika, or **2E** for Gon, Killua, or Hisoka.

If you previously used the combined research plugin, disable its duplicate costume hooks. Set `SelectableHisokaCostume`, `SelectableKurapikaCostume`, `SelectableHisoka2E`, `SelectableGon2E`, and `SelectableKillua2E` to `false` in `BepInEx/config/local.hxh.researchlogger.cfg`.

## Build

Run this in PowerShell with the path to your game installation.

```powershell
.\Build.ps1 -GameDirectory 'E:\games\HxHNENxIMPACT'
```

The build uses references from your local BepInEx installation and writes `dist/HxHCostumePicker.dll`. Entries can be toggled independently in `BepInEx/config/local.hxh.costumepicker.cfg`. The standalone build and the 2E in-match palettes have yet to be verified in-game. Online behavior is untested.
