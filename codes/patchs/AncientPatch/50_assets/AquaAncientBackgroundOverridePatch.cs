using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class AquaAncientBackgroundOverridePatch
{
    [HarmonyPatch(typeof(EventModel), nameof(EventModel.CreateBackgroundScene))]
    [HarmonyPrefix]
    public static bool Prefix(EventModel __instance, ref PackedScene __result)
    {
        try
        {
            if (__instance is not AquaAct2Ancient)
                return true;

            FileLogger.Write("[AquaAncientBackgroundOverridePatch] Intercepted AquaAct2Ancient.CreateBackgroundScene");

            string path = "res://AquaIronclad/scenes/events/background_scenes/aqua_act2_ancient.tscn";

            bool exists = ResourceLoader.Exists(path);
            FileLogger.Write("[AquaAncientBackgroundOverridePatch] Trying path = " + path);
            FileLogger.Write("[AquaAncientBackgroundOverridePatch] Exists = " + exists);

            var scene = ResourceLoader.Load<PackedScene>(path);
            FileLogger.Write("[AquaAncientBackgroundOverridePatch] Load result null? " + (scene == null));

            if (scene == null)
                return true;

            __result = scene;
            FileLogger.Write("[AquaAncientBackgroundOverridePatch] Replaced background scene successfully");
            return false;
        }
        catch (Exception ex)
        {
            FileLogger.Write("[AquaAncientBackgroundOverridePatch] Prefix EXCEPTION = " + ex);
            return true;
        }
    }
}