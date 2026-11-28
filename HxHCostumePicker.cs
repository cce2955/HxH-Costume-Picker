using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Henley.Battle;
using Henley.Character;
using Henley.UI.Views;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

[BepInPlugin("local.hxh.costumepicker", "HxH Costume Picker", "1.1.0")]
public sealed class HxHCostumePicker : BasePlugin
{
    private static ManualLogSource logger;

    public override void Load()
    {
        logger = Log;
        var harmony = new Harmony("local.hxh.costumepicker");
        selectableHisoka = Config.Bind("Costumes", "SelectableHisokaCostume", true,
            "Expose Hisoka costume 3, color 1 in the costume picker.").Value;
        selectableHisokaColorFive = Config.Bind("Costumes", "SelectableHisoka2E", true,
            "Expose Hisoka costume 2, color 5 in the costume picker.").Value;
        selectableGonColorFive = Config.Bind("Costumes", "SelectableGon2E", true,
            "Expose Gon costume 2, color 5 in the costume picker.").Value;
        selectableKilluaColorFive = Config.Bind("Costumes", "SelectableKillua2E", true,
            "Expose Killua costume 2, color 5 in the costume picker.").Value;
        selectableKurapika = Config.Bind("Costumes", "SelectableKurapikaCostume", true,
            "Expose Kurapika costume 2, color 1 in the costume picker.").Value;
        if (selectableHisoka || selectableHisokaColorFive || selectableGonColorFive
            || selectableKilluaColorFive || selectableKurapika)
        {
            harmony.Patch(AccessTools.DeclaredMethod(typeof(CharaSelectPartsCostume), "SetParam"),
                prefix: new HarmonyMethod(typeof(HxHCostumePicker), "PrepareCostumePicker"));
            harmony.Patch(AccessTools.DeclaredMethod(typeof(CharaSelectColorView), "StartView"),
                prefix: new HarmonyMethod(typeof(HxHCostumePicker), "PrepareColorView"));
            harmony.Patch(AccessTools.DeclaredMethod(typeof(CharaSelectTopView), "StartView"),
                prefix: new HarmonyMethod(typeof(HxHCostumePicker), "PrepareCharacterSelect"));
            logger.LogInfo("Installed costume picker hook: Hisoka=" + selectableHisoka
                + " Hisoka2E=" + selectableHisokaColorFive + " Gon2E=" + selectableGonColorFive
                + " Killua2E=" + selectableKilluaColorFive + " Kurapika=" + selectableKurapika);
        }
    }

    private static bool selectableHisoka;
    private static bool selectableHisokaColorFive;
    private static bool selectableGonColorFive;
    private static bool selectableKilluaColorFive;
    private static bool selectableKurapika;

    private static void PrepareCostumePicker(string __0)
    {
        if (string.IsNullOrEmpty(__0)) return;
        bool hisoka = __0 == "p03a" && selectableHisoka;
        bool colorFive = (__0 == "p01a" && selectableGonColorFive)
            || (__0 == "p02a" && selectableKilluaColorFive)
            || (__0 == "p03a" && selectableHisokaColorFive);
        bool possibleKurapika = selectableKurapika && (__0 == "p04a" || __0 == "p06a");
        if (!hisoka && !colorFive && !possibleKurapika) return;
        try
        {
            var characters = CharacterSystem.Instance;
            if (characters == null) return;
            var row = characters.GetDataParam(__0);
            if (row == null) return;
            if (hisoka) ExposeCostume(row, 2);
            if (possibleKurapika && characters.GetCharEnum(__0) == CharaEnum.Kurapika) ExposeCostume(row, 1);
            if (colorFive) ExposeColorFive(row);
        }
        catch (Exception error) { logger.LogError("Costume picker for " + __0 + ": " + error); }
    }

    private static void PrepareColorView(CharaSelectColorView __instance)
    {
        PrepareCostumePicker(__instance.CharacterId);
    }

    private static void PrepareCharacterSelect()
    {
        PrepareCostumePicker("p01a");
        PrepareCostumePicker("p02a");
        PrepareCostumePicker("p03a");
        PrepareCostumePicker("p04a");
        PrepareCostumePicker("p06a");
    }

    private static void ExposeColorFive(CharacterListDataParam row)
    {
        const int costumeIndex = 1;
        const int colorIndex = 4;
        var entries = row.CostumeColors;
        if (entries == null || entries.Length <= costumeIndex || entries[costumeIndex] == null) return;
        var costume = entries[costumeIndex];
        int count = row.GetCostumeColorCount(costumeIndex);
        if (count == colorIndex)
        {
            var type = typeof(CharacterListDataParam.CostumeColor);
            var variation = type.GetProperty("variation");
            var locked = type.GetProperty("LockedColorVariation");
            var oldColors = variation.GetValue(costume);
            var oldLocks = locked.GetValue(costume);
            if (oldColors == null || oldLocks == null) return;
            var colors = new Color[colorIndex + 1];
            var locks = new bool[colorIndex + 1];
            var colorItem = oldColors.GetType().GetProperty("Item");
            var lockItem = oldLocks.GetType().GetProperty("Item");
            for (int i = 0; i < colorIndex; i++)
            {
                colors[i] = (Color)colorItem.GetValue(oldColors, new object[] { i });
                locks[i] = (bool)lockItem.GetValue(oldLocks, new object[] { i });
            }
            colors[colorIndex] = Color.white;
            var newColors = Activator.CreateInstance(variation.PropertyType, new object[] { colors });
            var newLocks = Activator.CreateInstance(locked.PropertyType, new object[] { locks });
            variation.SetValue(costume, newColors);
            locked.SetValue(costume, newLocks);
            logger.LogInfo("COSTUME select added fighter=" + row.CharaId + " costume=2 color=5");
        }
        else if (count > colorIndex && row.IsCostumeColorLocked(costumeIndex, colorIndex))
        {
            row.UnlockCostumeColor(costumeIndex, colorIndex);
            logger.LogInfo("COSTUME select unlocked fighter=" + row.CharaId + " costume=2 color=5");
        }
    }

    private static void ExposeCostume(CharacterListDataParam row, int index)
    {
        var entries = row.CostumeColors;
        if (entries == null || entries.Length == 0) return;
        var costume = entries.Length > index ? entries[index] : null;
        if (costume != null && row.GetCostumeColorCount(index) > 0)
        {
            if (!costume.Locked && !row.IsCostumeColorLocked(index, 0)) return;
            row.UnlockCostume(index);
            row.UnlockCostumeColor(index, 0);
        }
        else
        {
            if (entries.Length <= index)
            {
                var expanded = new Il2CppReferenceArray<CharacterListDataParam.CostumeColor>(index + 1);
                for (int i = 0; i < entries.Length; i++) expanded[i] = entries[i];
                for (int i = entries.Length; i < index; i++) expanded[i] = CreateCostume(true);
                entries = expanded;
            }
            entries[index] = CreateCostume(false);
            row.CostumeColors = entries;
        }
        logger.LogInfo("COSTUME select enabled fighter=" + row.CharaId + " costume=" + (index + 1) + " color=1");
    }

    private static CharacterListDataParam.CostumeColor CreateCostume(bool locked)
    {
        var costume = new CharacterListDataParam.CostumeColor { Locked = locked };
        var type = typeof(CharacterListDataParam.CostumeColor);
        var colors = type.GetProperty("variation");
        var locks = type.GetProperty("LockedColorVariation");
        colors.SetValue(costume, Activator.CreateInstance(colors.PropertyType, new object[] { new[] { Color.white } }));
        locks.SetValue(costume, Activator.CreateInstance(locks.PropertyType, new object[] { new[] { locked } }));
        return costume;
    }

}
