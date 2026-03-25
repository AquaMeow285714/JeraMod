using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Events;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class NAncientDialogueLineSpeakerBypassPatch
{
    [HarmonyPatch(typeof(NAncientDialogueLine), "SetSpeakerIconVisible")]
    [HarmonyPrefix]
    public static bool Prefix(NAncientDialogueLine __instance)
    {
        try
        {
            FileLogger.Write("[SpeakerBypassPatch] SetSpeakerIconVisible intercepted -> bypassing");
            return false;
        }
        catch (Exception ex)
        {
            FileLogger.Write("[SpeakerBypassPatch] Prefix EXCEPTION = " + ex);
            return false;
        }
    }
}