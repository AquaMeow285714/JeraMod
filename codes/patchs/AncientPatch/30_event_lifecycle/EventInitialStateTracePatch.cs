using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EventInitialStateTracePatch
{
    [HarmonyPatch(typeof(EventModel), "SetInitialEventState")]
    [HarmonyPrefix]
    public static void SetInitialEventStatePrefix(EventModel __instance, bool isPreFinished)
    {
        try
        {
            FileLogger.Write("[EventInitialStateTracePatch] SetInitialEventState START => " +
                             __instance.GetType().FullName +
                             ", isPreFinished=" + isPreFinished);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventInitialStateTracePatch] SetInitialEventStatePrefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(EventModel), "SetInitialEventState")]
    [HarmonyPostfix]
    public static void SetInitialEventStatePostfix(EventModel __instance)
    {
        try
        {
            FileLogger.Write("[EventInitialStateTracePatch] SetInitialEventState END => " +
                             __instance.GetType().FullName +
                             ", CurrentOptions.Count=" + __instance.CurrentOptions.Count +
                             ", IsFinished=" + __instance.IsFinished);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventInitialStateTracePatch] SetInitialEventStatePostfix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(EventModel), "GenerateInitialOptionsWrapper")]
    [HarmonyPrefix]
    public static void GenerateInitialOptionsWrapperPrefix(EventModel __instance)
    {
        try
        {
            FileLogger.Write("[EventInitialStateTracePatch] GenerateInitialOptionsWrapper START => " +
                             __instance.GetType().FullName);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventInitialStateTracePatch] GenerateInitialOptionsWrapperPrefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(EventModel), "GenerateInitialOptionsWrapper")]
    [HarmonyPostfix]
    public static void GenerateInitialOptionsWrapperPostfix(EventModel __instance, System.Collections.Generic.IReadOnlyList<MegaCrit.Sts2.Core.Events.EventOption> __result)
    {
        try
        {
            FileLogger.Write("[EventInitialStateTracePatch] GenerateInitialOptionsWrapper END => " +
                             __instance.GetType().FullName +
                             ", result.Count=" + (__result?.Count ?? -1));

            if (__result != null)
            {
                for (int i = 0; i < __result.Count; i++)
                {
                    var opt = __result[i];
                    FileLogger.Write($"[EventInitialStateTracePatch] wrapper option[{i}] null? {opt == null}");
                    if (opt != null)
                    {
                        FileLogger.Write($"[EventInitialStateTracePatch] wrapper option[{i}].TextKey = {opt.TextKey}");
                        FileLogger.Write($"[EventInitialStateTracePatch] wrapper option[{i}].Title null? {opt.Title == null}");
                        FileLogger.Write($"[EventInitialStateTracePatch] wrapper option[{i}].Description null? {opt.Description == null}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventInitialStateTracePatch] GenerateInitialOptionsWrapperPostfix EXCEPTION = " + ex);
        }
    }
}