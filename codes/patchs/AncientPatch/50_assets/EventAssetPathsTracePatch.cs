using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EventAssetPathsTracePatch
{
    [HarmonyPatch(typeof(EventModel), nameof(EventModel.GetAssetPaths))]
    [HarmonyPostfix]
    public static void GetAssetPathsPostfix(EventModel __instance, IRunState runState, IEnumerable<string> __result)
    {
        try
        {
            FileLogger.Write("[EventAssetPathsTracePatch] GetAssetPaths POST => " + __instance.GetType().FullName);

            int i = 0;
            foreach (var path in __result)
            {
                FileLogger.Write($"[EventAssetPathsTracePatch] path[{i}] = {path}");
                i++;
            }

            FileLogger.Write("[EventAssetPathsTracePatch] path count = " + i);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventAssetPathsTracePatch] GetAssetPathsPostfix EXCEPTION = " + ex);
        }
    }
}