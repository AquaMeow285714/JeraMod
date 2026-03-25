using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class AlchemyGoldPotionImagePatch
{
    private const string PotionImagePath = "res://AquaIronclad/images/potions/alchemy_gold_potion.png";

    private static Texture2D? LoadPng(string path)
    {
        var image = new Image();
        var err = image.Load(path);
        if (err != Error.Ok)
        {
            FileLogger.Write("[PotionImagePatch] Load FAILED: " + path + " err=" + err);
            return null;
        }

        return ImageTexture.CreateFromImage(image);
    }

    static MethodBase? TargetMethod()
    {
        var method = AccessTools.PropertyGetter(typeof(PotionModel), nameof(PotionModel.Image));
        FileLogger.Write("[PotionImagePatch] TargetMethod=" + (method?.ToString() ?? "null"));
        return method;
    }

    [HarmonyPostfix]
    public static void Postfix(PotionModel __instance, ref Texture2D __result)
    {
        if (__instance.Id.Entry != "ALCHEMY_GOLD_POTION")
            return;

        var tex = LoadPng(PotionImagePath);
        if (tex != null)
        {
            __result = tex;
            FileLogger.Write("[PotionImagePatch] Image replaced");
        }
    }
}