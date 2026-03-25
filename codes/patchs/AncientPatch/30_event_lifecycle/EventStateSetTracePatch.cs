using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EventStateSetTracePatch
{
    [HarmonyPatch(typeof(EventModel), "SetEventState")]
    [HarmonyPrefix]
    public static void SetEventStatePrefix(
        EventModel __instance,
        LocString description,
        IEnumerable<EventOption> eventOptions)
    {
        try
        {
            FileLogger.Write("[EventStateSetTracePatch] SetEventState START => " + __instance.GetType().FullName);
            FileLogger.Write("[EventStateSetTracePatch] description null? " + (description == null));

            if (description != null)
            {
                FileLogger.Write("[EventStateSetTracePatch] description key = " + description.LocEntryKey);
            }

            var list = eventOptions == null ? null : new List<EventOption>(eventOptions);
            FileLogger.Write("[EventStateSetTracePatch] incoming options count = " + (list?.Count ?? -1));

            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var opt = list[i];
                    FileLogger.Write($"[EventStateSetTracePatch] option[{i}] null? {opt == null}");
                    if (opt != null)
                    {
                        FileLogger.Write($"[EventStateSetTracePatch] option[{i}].TextKey = {opt.TextKey}");
                        FileLogger.Write($"[EventStateSetTracePatch] option[{i}].Title null? {opt.Title == null}");
                        FileLogger.Write($"[EventStateSetTracePatch] option[{i}].Description null? {opt.Description == null}");
                        FileLogger.Write($"[EventStateSetTracePatch] option[{i}].IsLocked = {opt.IsLocked}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventStateSetTracePatch] SetEventStatePrefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(EventModel), "SetEventState")]
    [HarmonyPostfix]
    public static void SetEventStatePostfix(EventModel __instance)
    {
        try
        {
            FileLogger.Write("[EventStateSetTracePatch] SetEventState END => " +
                             __instance.GetType().FullName +
                             ", CurrentOptions.Count=" + __instance.CurrentOptions.Count +
                             ", IsFinished=" + __instance.IsFinished +
                             ", Description null? " + (__instance.Description == null));
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventStateSetTracePatch] SetEventStatePostfix EXCEPTION = " + ex);
        }
    }
}