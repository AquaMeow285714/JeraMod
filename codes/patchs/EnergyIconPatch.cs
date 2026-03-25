using System;
using System.IO;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;

namespace AquaIroncladMod;

[HarmonyPatch]
public static class EnergyPatch
{
    // 你当前的图片路径（先用绝对路径测试最稳）
    private static readonly string CustomEnergyPath =
        @"C:\Users\yuzhu\Downloads\STS2-Mod-Template-main\AquaIronclad\assets\AquaIronclad\images\ui\energy_ironclad_custom.png";

    static MethodBase? TargetMethod()
    {
        var atlasManagerType = AccessTools.TypeByName("MegaCrit.Sts2.Core.Assets.AtlasManager");
        if (atlasManagerType == null)
        {
            FileLogger.Write("[EnergyPatch] AtlasManager type NOT FOUND");
            return null;
        }

        FileLogger.Write("[EnergyPatch] Found AtlasManager type = " + atlasManagerType.FullName);

        var method = AccessTools.Method(
            atlasManagerType,
            "GetSprite",
            new[] { typeof(string), typeof(string) }
        );

        FileLogger.Write("[EnergyPatch] Hooking GetSprite = " + (method?.ToString() ?? "NULL"));
        return method;
    }

    static void Postfix(string __0, string __1, ref AtlasTexture? __result)
    {
        try
        {
            string atlasName = __0 ?? "";
            string spriteName = __1 ?? "";

            // 打 log 确认调用
            if (spriteName.Contains("energy", StringComparison.OrdinalIgnoreCase))
            {
                FileLogger.Write($"[EnergyPatch] ENERGY SPRITE => atlas={atlasName} sprite={spriteName}");
            }

            // 🎯 只替换 silent
            if (!string.Equals(atlasName, "ui_atlas", StringComparison.OrdinalIgnoreCase))
                return;

            if (!string.Equals(spriteName, "card/energy_silent", StringComparison.OrdinalIgnoreCase))
                return;

            FileLogger.Write("[EnergyPatch] MATCHED SILENT ENERGY");

            var tex = LoadTexture(CustomEnergyPath);
            if (tex == null)
            {
                FileLogger.Write("[EnergyPatch] Texture load FAILED");
                return;
            }

            var replacement = new AtlasTexture
            {
                Atlas = tex,
                Region = new Rect2(0, 0, tex.GetWidth(), tex.GetHeight())
            };

            __result = replacement;

            FileLogger.Write("[EnergyPatch] SUCCESS replaced SILENT energy");
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EnergyPatch] EXCEPTION: " + ex);
        }
    }

    private static Texture2D? LoadTexture(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                FileLogger.Write("[EnergyPatch] File NOT FOUND: " + path);
                return null;
            }

            var image = new Image();
            var err = image.Load(path);
            if (err != Error.Ok)
            {
                FileLogger.Write("[EnergyPatch] Image.Load FAILED: " + err);
                return null;
            }

            var texture = ImageTexture.CreateFromImage(image);
            return texture;
        }
        catch (Exception ex)
        {
            FileLogger.Write("[EnergyPatch] LoadTexture EXCEPTION: " + ex);
            return null;
        }
    }
}