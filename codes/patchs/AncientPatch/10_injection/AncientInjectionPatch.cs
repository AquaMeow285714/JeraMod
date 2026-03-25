using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;
using MegaCrit.Sts2.Core.Models.Acts;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class AncientInjectionPatch
{
    [HarmonyPatch(typeof(Overgrowth), "get_AllAncients")]
    [HarmonyPostfix]
    public static void AllAncientsPostfix(ref IEnumerable<AncientEventModel> __result)
    {
        try
        {
            FileLogger.Write("[AncientInjectionPatch] AllAncientsPostfix START");

            var original = __result?.ToList() ?? new List<AncientEventModel>();
            FileLogger.Write("[AncientInjectionPatch] Original count = " + original.Count);

            for (int i = 0; i < original.Count; i++)
            {
                var a = original[i];
                FileLogger.Write($"[AncientInjectionPatch] Original[{i}] type = {a?.GetType().FullName}, id = {a?.Id.Entry}");
            }

            var aqua = ModelDb.AncientEvent<AquaAct2Ancient>();
            FileLogger.Write("[AncientInjectionPatch] Replacement type = " + aqua.GetType().FullName + ", id = " + aqua.Id.Entry);

            __result = new AncientEventModel[]
            {
                aqua
            };

            FileLogger.Write("[AncientInjectionPatch] Replaced Overgrowth.AllAncients with AquaAct2Ancient only");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[AncientInjectionPatch] AllAncientsPostfix EXCEPTION = " + ex);
            throw;
        }
    }

    [HarmonyPatch(typeof(Overgrowth), nameof(Overgrowth.GetUnlockedAncients))]
    [HarmonyPostfix]
    public static void GetUnlockedAncientsPostfix(ref IEnumerable<AncientEventModel> __result, UnlockState unlockState)
    {
        try
        {
            FileLogger.Write("[AncientInjectionPatch] GetUnlockedAncientsPostfix START");

            var original = __result?.ToList() ?? new List<AncientEventModel>();
            FileLogger.Write("[AncientInjectionPatch] Original unlocked count = " + original.Count);

            for (int i = 0; i < original.Count; i++)
            {
                var a = original[i];
                FileLogger.Write($"[AncientInjectionPatch] Unlocked[{i}] type = {a?.GetType().FullName}, id = {a?.Id.Entry}");
            }

            var aqua = ModelDb.AncientEvent<AquaAct2Ancient>();
            FileLogger.Write("[AncientInjectionPatch] Replacement unlocked type = " + aqua.GetType().FullName + ", id = " + aqua.Id.Entry);

            __result = new AncientEventModel[]
            {
                aqua
            };

            FileLogger.Write("[AncientInjectionPatch] Replaced Overgrowth.GetUnlockedAncients with AquaAct2Ancient only");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[AncientInjectionPatch] GetUnlockedAncientsPostfix EXCEPTION = " + ex);
            throw;
        }
    }
}