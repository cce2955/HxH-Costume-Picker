# HxH Costume Picker

A BepInEx IL2CPP plugin for the PC version of Hunter × Hunter Nen × Impact. It adds Hisoka **3A** and Kurapika **2A** to the existing character-select costume picker. The plugin uses costume assets present in the game. Both entries were confirmed with the original research plugin on game version 1.4.1.

## Install

1. Set up BepInEx IL2CPP for the game and launch it once to generate the interop assemblies.
2. Close the game and put `HxHCostumePicker.dll` in `BepInEx/plugins`.
3. Open character select and choose **3A** for Hisoka or **2A** for Kurapika.

If you previously used the combined research plugin, disable its duplicate costume hooks by setting `SelectableHisokaCostume` and `SelectableKurapikaCostume` to `false` in `BepInEx/config/local.hxh.researchlogger.cfg`.

## Build

Run this in PowerShell with the path to your game installation.

```powershell
.\Build.ps1 -GameDirectory 'E:\games\HxHNENxIMPACT'
```

The build uses references from your local BepInEx installation and writes `dist/HxHCostumePicker.dll`. Visible costume entries can be toggled independently in `BepInEx/config/local.hxh.costumepicker.cfg`. Compatibility was checked in local character select. Online behavior is untested.
