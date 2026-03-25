using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EventSceneCreateTracePatch
{
    [HarmonyPatch(typeof(EventModel), nameof(EventModel.CreateScene))]
    [HarmonyPrefix]
    public static void CreateScenePrefix(EventModel __instance)
    {
        try
        {
            FileLogger.Write("[EventSceneCreateTracePatch] CreateScene START => " +
                             __instance.GetType().FullName +
                             ", LayoutType=" + __instance.LayoutType);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventSceneCreateTracePatch] CreateScenePrefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(EventModel), nameof(EventModel.CreateScene))]
    [HarmonyPostfix]
    public static void CreateScenePostfix(EventModel __instance, PackedScene __result)
    {
        try
        {
            FileLogger.Write("[EventSceneCreateTracePatch] CreateScene END => " +
                             __instance.GetType().FullName +
                             ", result null? " + (__result == null));
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventSceneCreateTracePatch] CreateScenePostfix EXCEPTION = " + ex);
        }
    }
}