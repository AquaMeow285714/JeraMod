using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Events;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class NAncientEventLayoutExceptionTracePatch
{
    [HarmonyPatch(typeof(NAncientEventLayout), "_Ready")]
    [HarmonyFinalizer]
    public static Exception ReadyFinalizer(Exception __exception)
    {
        if (__exception != null)
        {
            FileLogger.Write("[NAncientEventLayoutExceptionTracePatch] _Ready EXCEPTION = " + __exception);
        }
        return __exception;
    }

    [HarmonyPatch(typeof(NAncientEventLayout), "InitializeVisuals")]
    [HarmonyFinalizer]
    public static Exception InitializeVisualsFinalizer(Exception __exception)
    {
        if (__exception != null)
        {
            FileLogger.Write("[NAncientEventLayoutExceptionTracePatch] InitializeVisuals EXCEPTION = " + __exception);
        }
        return __exception;
    }

    [HarmonyPatch(typeof(NAncientEventLayout), nameof(NAncientEventLayout.SetDialogue))]
    [HarmonyFinalizer]
    public static Exception SetDialogueFinalizer(Exception __exception)
    {
        if (__exception != null)
        {
            FileLogger.Write("[NAncientEventLayoutExceptionTracePatch] SetDialogue EXCEPTION = " + __exception);
        }
        return __exception;
    }

    [HarmonyPatch(typeof(NAncientEventLayout), nameof(NAncientEventLayout.OnSetupComplete))]
    [HarmonyFinalizer]
    public static Exception OnSetupCompleteFinalizer(Exception __exception)
    {
        if (__exception != null)
        {
            FileLogger.Write("[NAncientEventLayoutExceptionTracePatch] OnSetupComplete EXCEPTION = " + __exception);
        }
        return __exception;
    }

    [HarmonyPatch(typeof(NAncientEventLayout), "SetDialogueLineAndAnimate")]
    [HarmonyFinalizer]
    public static Exception SetDialogueLineAndAnimateFinalizer(Exception __exception)
    {
        if (__exception != null)
        {
            FileLogger.Write("[NAncientEventLayoutExceptionTracePatch] SetDialogueLineAndAnimate EXCEPTION = " + __exception);
        }
        return __exception;
    }
}