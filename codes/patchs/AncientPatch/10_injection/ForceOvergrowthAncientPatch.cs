using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Unlocks;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class ForceOvergrowthAllAncientsPatch
{
    static MethodBase? TargetMethod()
    {
        var method = AccessTools.PropertyGetter(typeof(Overgrowth), nameof(Overgrowth.AllAncients));
        FileLogger.Write("[ForceOvergrowthAllAncientsPatch] TargetMethod = " + (method?.ToString() ?? "null"));
        return method;
    }

    [HarmonyPostfix]
    public static void Postfix(ref IEnumerable<AncientEventModel> __result)
    {
        __result = new[]
        {
            ModelDb.AncientEvent<AquaAct2Ancient>()
        };

        FileLogger.Write("[ForceOvergrowthAllAncientsPatch] Forced Overgrowth.AllAncients = AquaAct2Ancient only");
    }
}

[HarmonyPatch]
public static class ForceOvergrowthUnlockedAncientsPatch
{
    static MethodBase? TargetMethod()
    {
        var method = AccessTools.Method(typeof(Overgrowth), nameof(Overgrowth.GetUnlockedAncients));
        FileLogger.Write("[ForceOvergrowthUnlockedAncientsPatch] TargetMethod = " + (method?.ToString() ?? "null"));
        return method;
    }

    [HarmonyPostfix]
    public static void Postfix(UnlockState unlockState, ref IEnumerable<AncientEventModel> __result)
    {
        __result = new[]
        {
            ModelDb.AncientEvent<AquaAct2Ancient>()
        };

        FileLogger.Write("[ForceOvergrowthUnlockedAncientsPatch] Forced Overgrowth.GetUnlockedAncients = AquaAct2Ancient only");
    }
}