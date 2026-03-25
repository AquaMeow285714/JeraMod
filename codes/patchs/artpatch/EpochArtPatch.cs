using System;
using System.IO;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Timeline;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class Silent1PortraitPatch
{
    private const string SmallPortraitPath = "res://AquaIronclad/images/timeline/epoch_portraits/silent1_epoch_small.png";

    private static Texture2D? LoadPngAsTexture(string path)
    {
        var image = new Image();
        var err = image.Load(path);
        if (err != Error.Ok)
        {
            FileLogger.Write("[Silent1PortraitPatch] Image.Load FAILED: " + path + " err = " + err);
            return null;
        }

        return ImageTexture.CreateFromImage(image);
    }

    static MethodBase? TargetMethod()
    {
        var method = AccessTools.PropertyGetter(typeof(EpochModel), nameof(EpochModel.Portrait));
        FileLogger.Write("[Silent1PortraitPatch] TargetMethod = " + (method?.ToString() ?? "null"));
        return method;
    }

    [HarmonyPostfix]
    public static void Postfix(EpochModel __instance, ref Texture2D __result)
    {
        if (__instance.Id != "SILENT1_EPOCH")
            return;

        var tex = LoadPngAsTexture(SmallPortraitPath);
        if (tex != null)
        {
            __result = tex;
            FileLogger.Write("[Silent1PortraitPatch] Replaced Portrait with custom small image.");
        }
        else
        {
            FileLogger.Write("[Silent1PortraitPatch] FAILED to create texture from " + SmallPortraitPath);
        }
    }
}

[HarmonyPatch]
public static class Silent1BigPortraitPatch
{
    private const string BigPortraitPath = "res://AquaIronclad/images/timeline/epoch_portraits/silent1_epoch_big.png";

    private static Texture2D? LoadPngAsTexture(string path)
    {
        var image = new Image();
        var err = image.Load(path);
        if (err != Error.Ok)
        {
            FileLogger.Write("[Silent1BigPortraitPatch] Image.Load FAILED: " + path + " err = " + err);
            return null;
        }

        return ImageTexture.CreateFromImage(image);
    }

    static MethodBase? TargetMethod()
    {
        var method = AccessTools.PropertyGetter(typeof(EpochModel), nameof(EpochModel.BigPortrait));
        FileLogger.Write("[Silent1BigPortraitPatch] TargetMethod = " + (method?.ToString() ?? "null"));
        return method;
    }

    [HarmonyPostfix]
    public static void Postfix(EpochModel __instance, ref Texture2D __result)
    {
        if (__instance.Id != "SILENT1_EPOCH")
            return;

        var tex = LoadPngAsTexture(BigPortraitPath);
        if (tex != null)
        {
            __result = tex;
            FileLogger.Write("[Silent1BigPortraitPatch] Replaced BigPortrait with custom big image.");
        }
        else
        {
            FileLogger.Write("[Silent1BigPortraitPatch] FAILED to create texture from " + BigPortraitPath);
        }
    }
}