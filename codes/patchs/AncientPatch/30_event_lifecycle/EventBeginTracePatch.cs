using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EventBeginTracePatch
{
    [HarmonyPatch(typeof(EventModel), nameof(EventModel.BeginEvent))]
    [HarmonyPrefix]
    public static void BeginEventPrefix(EventModel __instance, Player player, bool isPreFinished)
    {
        try
        {
            FileLogger.Write("[EventBeginTracePatch] BeginEvent START => " +
                             __instance.GetType().FullName +
                             ", Id=" + __instance.Id.Entry +
                             ", player=" + player?.GetType().FullName +
                             ", isPreFinished=" + isPreFinished);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventBeginTracePatch] BeginEventPrefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(EventModel), nameof(EventModel.BeginEvent))]
    [HarmonyPostfix]
    public static void BeginEventPostfix(EventModel __instance)
    {
        try
        {
            FileLogger.Write("[EventBeginTracePatch] BeginEvent END => " +
                             __instance.GetType().FullName +
                             ", IsFinished=" + __instance.IsFinished);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventBeginTracePatch] BeginEventPostfix EXCEPTION = " + ex);
        }
    }
}