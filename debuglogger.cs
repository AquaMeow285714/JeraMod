using MegaCrit.Sts2.Core.Logging;

namespace AquaIroncladMod;

public static class DebugLogger
{
    public static void Info(string message)
    {
        MegaCrit.Sts2.Core.Logging.Log.Info("[AQUA DEBUG] " + message);
    }

    public static void Warn(string message)
    {
        MegaCrit.Sts2.Core.Logging.Log.Warn("[AQUA DEBUG] " + message);
    }

    public static void Error(string message)
    {
        MegaCrit.Sts2.Core.Logging.Log.Error("[AQUA DEBUG] " + message);
    }
}