using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class AncientLocPopulateTracePatch
{
    [HarmonyPatch(typeof(AncientDialogueSet), nameof(AncientDialogueSet.PopulateLocKeys))]
    [HarmonyPrefix]
    public static void PopulateLocKeysPrefix(AncientDialogueSet __instance, string ancientEntry)
    {
        try
        {
            FileLogger.Write("[AncientLocPopulateTracePatch] PopulateLocKeys START ancientEntry=" + ancientEntry);
            FileLogger.Write("[AncientLocPopulateTracePatch] FirstVisitEverDialogue null? " + (__instance.FirstVisitEverDialogue == null));
            FileLogger.Write("[AncientLocPopulateTracePatch] CharacterDialogues null? " + (__instance.CharacterDialogues == null));
            FileLogger.Write("[AncientLocPopulateTracePatch] AgnosticDialogues null? " + (__instance.AgnosticDialogues == null));
            FileLogger.Write("[AncientLocPopulateTracePatch] CharacterDialogues.Count = " + (__instance.CharacterDialogues?.Count ?? -1));
            FileLogger.Write("[AncientLocPopulateTracePatch] AgnosticDialogues.Count = " + (__instance.AgnosticDialogues?.Count ?? -1));
        }
        catch (Exception ex)
        {
            FileLogger.Write("[AncientLocPopulateTracePatch] PopulateLocKeysPrefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(AncientDialogueSet), nameof(AncientDialogueSet.PopulateLocKeys))]
    [HarmonyPostfix]
    public static void PopulateLocKeysPostfix(string ancientEntry)
    {
        try
        {
            FileLogger.Write("[AncientLocPopulateTracePatch] PopulateLocKeys END ancientEntry=" + ancientEntry);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[AncientLocPopulateTracePatch] PopulateLocKeysPostfix EXCEPTION = " + ex);
        }
    }
}