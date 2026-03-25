using System;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace AquaIroncladMod;

[ModInitializer(nameof(Init))]
public static class MyCharacterBootstrap
{
    private static bool _initialized;

    public static void Init()
    {
        if (_initialized) return;
        _initialized = true;

        FileLogger.Write("===== MOD INIT START =====");
        FileLogger.Write("Assembly = " + Assembly.GetExecutingAssembly().FullName);

        try
        {
            FileLogger.Write("===== Before PatchAll =====");
            new Harmony("aqua.aquaironclad").PatchAll(Assembly.GetExecutingAssembly());
            FileLogger.Write("===== After PatchAll =====");
        }
        catch (Exception ex)
        {
            FileLogger.Write("===== PATCH ERROR ===== " + ex);
            throw;
        }

        FileLogger.Write("===== MOD INIT END =====");
    }
}