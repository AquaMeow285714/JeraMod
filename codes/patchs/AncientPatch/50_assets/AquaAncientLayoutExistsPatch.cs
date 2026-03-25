using System;
using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class AquaAncientLayoutExistsPatch
{
    [HarmonyPatch(typeof(AquaAct2Ancient), nameof(AquaAct2Ancient.GetAssetPaths))]
    [HarmonyPostfix]
    public static void GetAssetPathsPostfix(AquaAct2Ancient __instance, IRunState runState, IEnumerable<string> __result)
    {
        try
        {
            int i = 0;
            foreach (var path in __result)
            {
                bool exists = ResourceLoader.Exists(path);
                FileLogger.Write($"[AquaAncientLayoutExistsPatch] path[{i}] = {path}, exists = {exists}");
                i++;
            }
        }
        catch (Exception ex)
        {
            FileLogger.Write("[AquaAncientLayoutExistsPatch] GetAssetPathsPostfix EXCEPTION = " + ex);
        }
    }
}