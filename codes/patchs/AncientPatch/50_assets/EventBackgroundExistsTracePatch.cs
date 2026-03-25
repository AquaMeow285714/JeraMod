using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EventBackgroundExistsTracePatch
{
    [HarmonyPatch(typeof(EventModel), nameof(EventModel.CreateBackgroundScene))]
    [HarmonyPrefix]
    public static void CreateBackgroundScenePrefix(EventModel __instance)
    {
        try
        {
            string expectedPath = "res://scenes/events/background_scenes/" + __instance.Id.Entry.ToLowerInvariant() + ".tscn";
            bool exists = ResourceLoader.Exists(expectedPath);

            FileLogger.Write("[EventBackgroundExistsTracePatch] CreateBackgroundScene START => " + __instance.GetType().FullName);
            FileLogger.Write("[EventBackgroundExistsTracePatch] expectedPath = " + expectedPath);
            FileLogger.Write("[EventBackgroundExistsTracePatch] exists = " + exists);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventBackgroundExistsTracePatch] CreateBackgroundScenePrefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(EventModel), nameof(EventModel.CreateBackgroundScene))]
    [HarmonyPostfix]
    public static void CreateBackgroundScenePostfix(EventModel __instance, PackedScene __result)
    {
        try
        {
            FileLogger.Write("[EventBackgroundExistsTracePatch] CreateBackgroundScene END => " +
                             __instance.GetType().FullName +
                             ", result = " + (__result == null ? "null" : "non-null"));
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventBackgroundExistsTracePatch] CreateBackgroundScenePostfix EXCEPTION = " + ex);
        }
    }
}