using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using Godot;
using MegaCrit.Sts2.Core.Timeline;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EpochPortraitGetterPatch
{
    static MethodBase? TargetMethod()
    {
        return AccessTools.PropertyGetter(typeof(EpochModel), nameof(EpochModel.Portrait));
    }

    [HarmonyPostfix]
    public static void Postfix(EpochModel __instance, Texture2D __result)
    {
        if (__instance.Id == "SILENT1_EPOCH")
        {
            FileLogger.Write("[EpochPortraitGetterPatch] Portrait used for SILENT1_EPOCH");
        }
    }
}

[HarmonyPatch]
public static class EpochBigPortraitGetterPatch
{
    static MethodBase? TargetMethod()
    {
        return AccessTools.PropertyGetter(typeof(EpochModel), nameof(EpochModel.BigPortrait));
    }

    [HarmonyPostfix]
    public static void Postfix(EpochModel __instance, Texture2D __result)
    {
        if (__instance.Id == "SILENT1_EPOCH")
        {
            FileLogger.Write("[EpochBigPortraitGetterPatch] BigPortrait used for SILENT1_EPOCH");
        }
    }
}