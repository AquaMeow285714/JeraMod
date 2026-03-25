using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EventNodeAttachTracePatch
{
    [HarmonyPatch(typeof(EventModel), nameof(EventModel.SetNode))]
    [HarmonyPrefix]
    public static void SetNodePrefix(EventModel __instance, Control node)
    {
        try
        {
            FileLogger.Write("[EventNodeAttachTracePatch] SetNode START => " +
                             __instance.GetType().FullName +
                             ", nodeType=" + node?.GetType().FullName +
                             ", LayoutType=" + __instance.LayoutType);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventNodeAttachTracePatch] SetNodePrefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(EventModel), nameof(EventModel.SetNode))]
    [HarmonyPostfix]
    public static void SetNodePostfix(EventModel __instance)
    {
        try
        {
            FileLogger.Write("[EventNodeAttachTracePatch] SetNode END => " +
                             __instance.GetType().FullName +
                             ", Node null? " + (__instance.Node == null));
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EventNodeAttachTracePatch] SetNodePostfix EXCEPTION = " + ex);
        }
    }
}