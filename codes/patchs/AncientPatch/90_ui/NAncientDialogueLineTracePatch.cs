using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Events;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class NAncientDialogueLineTracePatch
{
    [HarmonyPatch(typeof(NAncientDialogueLine), "PlaySfx")]
    [HarmonyPrefix]
    public static void PlaySfxPrefix(NAncientDialogueLine __instance)
    {
        try
        {
            FileLogger.Write("[DialogueLine] PlaySfx START");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[DialogueLine] PlaySfx Prefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientDialogueLine), "PlaySfx")]
    [HarmonyFinalizer]
    public static Exception PlaySfxFinalizer(Exception __exception)
    {
        if (__exception != null)
        {
            FileLogger.Write("[DialogueLine] PlaySfx EXCEPTION = " + __exception);
        }
        return __exception;
    }

    [HarmonyPatch(typeof(NAncientDialogueLine), "SetSpeakerIconVisible")]
    [HarmonyFinalizer]
    public static Exception SpeakerIconFinalizer(Exception __exception)
    {
        if (__exception != null)
        {
            FileLogger.Write("[DialogueLine] SetSpeakerIconVisible EXCEPTION = " + __exception);
        }
        return __exception;
    }
}