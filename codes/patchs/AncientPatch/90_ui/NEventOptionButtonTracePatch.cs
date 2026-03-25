using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Events;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class NEventOptionButtonTracePatch
{
    [HarmonyPatch(typeof(NEventOptionButton), "EnableButton")]
    [HarmonyFinalizer]
    public static Exception EnableButtonFinalizer(Exception __exception)
    {
        if (__exception != null)
        {
            FileLogger.Write("[OptionButton] EnableButton EXCEPTION = " + __exception);
        }
        return __exception;
    }
}