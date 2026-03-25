using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class RelicArtPatch
{
    private static Texture2D? LoadPng(string path)
    {
        var image = new Image();
        var err = image.Load(path);
        if (err != Error.Ok)
        {
            FileLogger.Write("[RelicArtPatch] Load FAILED: " + path + " err=" + err);
            return null;
        }

        return ImageTexture.CreateFromImage(image);
    }

    static MethodBase? TargetMethod()
    {
        var method = AccessTools.PropertyGetter(typeof(RelicModel), nameof(RelicModel.Icon));
        FileLogger.Write("[RelicArtPatch] TargetMethod = " + (method?.ToString() ?? "null"));
        return method;
    }

    [HarmonyPostfix]
    public static void Postfix(RelicModel __instance, ref Texture2D __result)
    {
        string? path = __instance.Id.Entry switch
        {
            "AQUA_EGGPLANT" => "res://AquaIronclad/images/relics/aqua_eggplant.png",
            "AQUA_EGGPLANT_TWO" => "res://AquaIronclad/images/relics/aqua_eggplant_two.png",
            "AQUA_EGGPLANT_THREE" => "res://AquaIronclad/images/relics/aqua_eggplant_three.png",
            "AQUA_EGGPLANT_FOUR" => "res://AquaIronclad/images/relics/aqua_eggplant_four.png",
            "AQUA_EGGPLANT_FIVE" => "res://AquaIronclad/images/relics/aqua_eggplant_five.png",
            "MUSHROOM_ONE" => "res://AquaIronclad/images/relics/mushroom_one.png",
            "MUSHROOM_TWO" => "res://AquaIronclad/images/relics/mushroom_two.png",
            "MUSHROOM_THREE" => "res://AquaIronclad/images/relics/mushroom_three.png",
            _ => null
        };

        if (path == null)
            return;

        var tex = LoadPng(path);
        if (tex != null)
        {
            __result = tex;
            FileLogger.Write("[RelicArtPatch] Replaced art for " + __instance.Id.Entry);
        }
    }
}