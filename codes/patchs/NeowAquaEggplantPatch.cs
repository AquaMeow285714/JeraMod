using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;

namespace AquaIroncladMod;

[HarmonyPatch(typeof(Neow), "GenerateInitialOptions")]
public static class NeowAquaEggplantPatch
{
    private static readonly MethodInfo? RelicOptionMethod =
        AccessTools.Method(
            typeof(AncientEventModel),
            "RelicOption",
            new[] { typeof(MegaCrit.Sts2.Core.Models.RelicModel), typeof(string), typeof(string) }
        );

    [HarmonyPostfix]
    public static void Postfix(Neow __instance, ref IReadOnlyList<EventOption> __result)
    {
        try
        {
            FileLogger.Write("[NeowAquaEggplantPatch] Postfix start");

            if (__instance.Owner?.RunState?.Modifiers.Count > 0)
            {
                FileLogger.Write("[NeowAquaEggplantPatch] Skip: modifiers present");
                return;
            }

            if (RelicOptionMethod == null)
            {
                FileLogger.Write("[NeowAquaEggplantPatch] Skip: RelicOptionMethod == null");
                return;
            }

            var relic = ModelDb.Relic<AquaEggplantTwo>().ToMutable();
            FileLogger.Write("[NeowAquaEggplantPatch] Created relic = " + relic.Id.Entry);

            var option = RelicOptionMethod.Invoke(
                __instance,
                new object?[]
                {
                    relic,
                    "INITIAL",
                    "NEOW.pages.DONE.POSITIVE.description"
                }
            ) as EventOption;

            FileLogger.Write("[NeowAquaEggplantPatch] Invoke done, option null? " + (option == null));

            if (option == null)
                return;

            var list = __result.ToList();
            FileLogger.Write("[NeowAquaEggplantPatch] Original option count = " + list.Count);

            // 不追加，直接替换最后一个，最稳
            if (list.Count > 0)
            {
                list[list.Count - 1] = option;
                FileLogger.Write("[NeowAquaEggplantPatch] Replaced last option with AquaEggplantFour");
            }
            else
            {
                list.Add(option);
                FileLogger.Write("[NeowAquaEggplantPatch] Added AquaEggplantFour as first option");
            }

            __result = list;
            FileLogger.Write("[NeowAquaEggplantPatch] Postfix end OK");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NeowAquaEggplantPatch] EXCEPTION: " + ex);
        }
    }
}