using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Nodes.Events;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class NAncientEventLayoutTracePatch
{
    [HarmonyPatch(typeof(NAncientEventLayout), "_Ready")]
    [HarmonyPrefix]
    public static void ReadyPrefix(NAncientEventLayout __instance)
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] _Ready START instance=" + __instance.GetType().FullName);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] _Ready Prefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientEventLayout), "_Ready")]
    [HarmonyPostfix]
    public static void ReadyPostfix(NAncientEventLayout __instance)
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] _Ready END instance=" + __instance.GetType().FullName);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] _Ready Postfix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientEventLayout), "InitializeVisuals")]
    [HarmonyPrefix]
    public static void InitializeVisualsPrefix()
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] InitializeVisuals START");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] InitializeVisuals Prefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientEventLayout), "InitializeVisuals")]
    [HarmonyPostfix]
    public static void InitializeVisualsPostfix()
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] InitializeVisuals END");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] InitializeVisuals Postfix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientEventLayout), nameof(NAncientEventLayout.SetDialogue))]
    [HarmonyPrefix]
    public static void SetDialoguePrefix(IReadOnlyList<AncientDialogueLine> lines)
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] SetDialogue START lines.Count=" + (lines?.Count ?? -1));

            if (lines != null)
            {
                for (int i = 0; i < lines.Count; i++)
                {
                    var line = lines[i];
                    FileLogger.Write($"[NAncientEventLayoutTracePatch] line[{i}] null? {line == null}");
                    if (line != null)
                    {
                        FileLogger.Write($"[NAncientEventLayoutTracePatch] line[{i}].LineText null? {line.LineText == null}");
                        FileLogger.Write($"[NAncientEventLayoutTracePatch] line[{i}].NextButtonText null? {line.NextButtonText == null}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] SetDialogue Prefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientEventLayout), nameof(NAncientEventLayout.SetDialogue))]
    [HarmonyPostfix]
    public static void SetDialoguePostfix()
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] SetDialogue END");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] SetDialogue Postfix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientEventLayout), nameof(NAncientEventLayout.OnSetupComplete))]
    [HarmonyPrefix]
    public static void OnSetupCompletePrefix()
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] OnSetupComplete START");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] OnSetupComplete Prefix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientEventLayout), nameof(NAncientEventLayout.OnSetupComplete))]
    [HarmonyPostfix]
    public static void OnSetupCompletePostfix()
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] OnSetupComplete END");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] OnSetupComplete Postfix EXCEPTION = " + ex);
        }
    }

    [HarmonyPatch(typeof(NAncientEventLayout), "SetDialogueLineAndAnimate")]
[HarmonyPrefix]
public static void SetDialogueLineAndAnimatePrefix(NAncientEventLayout __instance, int lineIndex)
{
    try
    {
        FileLogger.Write("[Layout] SetDialogueLine START lineIndex=" + lineIndex);

        var t = typeof(NAncientEventLayout);

        var dialogueField = AccessTools.Field(t, "_dialogue");
        var containerField = AccessTools.Field(t, "_dialogueContainer");

        var dialogue = dialogueField?.GetValue(__instance) as System.Collections.ICollection;
        var container = containerField?.GetValue(__instance) as Godot.Node;

        FileLogger.Write("[Layout] dialogue count = " + (dialogue?.Count ?? -1));
        FileLogger.Write("[Layout] container child count = " + (container?.GetChildCount() ?? -1));
    }
    catch (Exception ex)
    {
        FileLogger.Write("[Layout] Prefix EXCEPTION = " + ex);
    }
}
    [HarmonyPatch(typeof(NAncientEventLayout), "SetDialogueLineAndAnimate")]
    [HarmonyPostfix]
    public static void SetDialogueLineAndAnimatePostfix(int lineIndex)
    {
        try
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] SetDialogueLineAndAnimate END lineIndex=" + lineIndex);
        }
        catch (Exception ex)
        {
            FileLogger.Write("[NAncientEventLayoutTracePatch] SetDialogueLineAndAnimate Postfix EXCEPTION = " + ex);
        }
    }
}