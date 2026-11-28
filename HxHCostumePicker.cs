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

[BepInPlugin("local.hxh.costumepicker", "HxH Costume Picker", "1.0.0")]
public sealed class HxHCostumePicker : BasePlugin
{
    private static ManualLogSource logger;

    public override void Load()
    {
        logger = Log;
        var harmony = new Harmony("local.hxh.costumepicker");
        selectableHisoka = Config.Bind("Costumes", "SelectableHisokaCostume", true,
            "Expose Hisoka costume 3, color 1 in the costume picker.").Value;
        selectableKurapika = Config.Bind("Costumes", "SelectableKurapikaCostume", true,
            "Expose Kurapika costume 2, color 1 in the costume picker.").Value;
        if (selectableHisoka || selectableKurapika)
        {
            harmony.Patch(AccessTools.DeclaredMethod(typeof(CharaSelectPartsCostume), "SetParam"),
                prefix: new HarmonyMethod(typeof(HxHCostumePicker), "PrepareCostumePicker"));
            harmony.Patch(AccessTools.DeclaredMethod(typeof(CharaSelectColorView), "StartView"),
                prefix: new HarmonyMethod(typeof(HxHCostumePicker), "PrepareColorView"));
            harmony.Patch(AccessTools.DeclaredMethod(typeof(CharaSelectTopView), "StartView"),
                prefix: new HarmonyMethod(typeof(HxHCostumePicker), "PrepareCharacterSelect"));
            logger.LogInfo("Installed costume picker hook: Hisoka=" + selectableHisoka
                + " Kurapika=" + selectableKurapika);
        }
    }

    private static bool selectableHisoka;
    private static bool selectableKurapika;

    private static void PrepareCostumePicker(string __0)
    {
        if (string.IsNullOrEmpty(__0)) return;
        bool hisoka = __0 == "p03a" && selectableHisoka;
        if (!hisoka && (!selectableKurapika || (__0 != "p04a" && __0 != "p06a"))) return;
        try
        {
            var characters = CharacterSystem.Instance;
            if (characters == null || (!hisoka && characters.GetCharEnum(__0) != CharaEnum.Kurapika)) return;
            var row = characters.GetDataParam(__0);
            if (row != null) ExposeCostume(row, hisoka ? 2 : 1);
        }
        catch (Exception error) { logger.LogError("Costume picker for " + __0 + ": " + error); }
    }

    private static void PrepareColorView(CharaSelectColorView __instance)
    {
        PrepareCostumePicker(__instance.CharacterId);
    }

    private static void PrepareCharacterSelect()
    {
        PrepareCostumePicker("p04a");
        PrepareCostumePicker("p06a");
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
