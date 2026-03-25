using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace AquaIroncladMod.Patches;

[HarmonyPatch(typeof(NCard), "Reload")]
public static class SilentCardTypeColorPatch
{
    private static Texture2D? _attackIcon;
    private static Texture2D? _skillIcon;
    private static Texture2D? _powerIcon;

    private static Texture2D? TryLoadPng(params string[] paths)
    {
        foreach (var path in paths)
        {
            try
            {
                var image = new Image();
                var err = image.Load(path);
                if (err == Error.Ok)
                {
                    FileLogger.Write("[SilentPatch] Load OK: " + path);
                    return ImageTexture.CreateFromImage(image);
                }

                FileLogger.Write("[SilentPatch] Load FAILED: " + path + " err=" + err);
            }
            catch (Exception e)
            {
                FileLogger.Write("[SilentPatch] EXCEPTION loading " + path + " => " + e);
            }
        }

        return null;
    }

    private static Texture2D? GetEnergyIcon(string type)
    {
        switch (type)
        {
            case "Attack":
                return _attackIcon ??= TryLoadPng(
                    "res://AquaIronclad/images/ui/energy_silent_custom_attack.png",
                    "res://images/ui/energy_silent_custom_attack.png"
                );

            case "Skill":
                return _skillIcon ??= TryLoadPng(
                    "res://AquaIronclad/images/ui/energy_silent_custom_skill.png",
                    "res://images/ui/energy_silent_custom_skill.png"
                );

            case "Power":
                return _powerIcon ??= TryLoadPng(
                    "res://AquaIronclad/images/ui/energy_silent_custom_power.png",
                    "res://images/ui/energy_silent_custom_power.png"
                );
        }

        return null;
    }

    [HarmonyPostfix]
    public static void Postfix(NCard __instance)
    {
        try
        {
            var model = __instance?.Model;
            if (model == null)
                return;

            if (model.Pool?.EnergyColorName != "silent")
                return;

            string type = model.Type.ToString();

            Color tint;
            switch (type)
            {
                case "Attack":
                    tint = new Color("FF3B30"); // 鲜红
                    break;

                case "Skill":
                    tint = new Color("007AFF"); // 鲜蓝
                    break;

                case "Power":
                    tint = new Color("34C759"); // 鲜绿
                    break;

                default:
                    return;
            }

            ApplyTint(__instance, tint);

            var energyNode = __instance.GetNodeOrNull<TextureRect>("%EnergyIcon");
            if (energyNode != null)
            {
                var tex = GetEnergyIcon(type);
                if (tex != null)
                {
                    energyNode.Texture = tex;
                    FileLogger.Write("[SilentPatch] energy icon replaced for " + type);
                }
            }

            FileLogger.Write("[SilentPatch] applied type=" + type);
        }
        catch (Exception e)
        {
            FileLogger.Write("[SilentPatch] ERROR: " + e);
        }
    }

    private static void ApplyTint(NCard card, Color tint)
    {
        string[] paths =
        {
            "%Frame",
            "%TitleBanner",
            "%PortraitBorder",
            "%TypePlaque",
            "%Background",
            "%CardBackground",
            "%Banner",
        };

        foreach (var p in paths)
        {
            var node = card.GetNodeOrNull<CanvasItem>(p);
            if (node != null)
                node.Modulate = tint;
        }
    }
}