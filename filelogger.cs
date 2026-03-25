using System;
using System.IO;

namespace AquaIroncladMod;

public static class FileLogger
{
    private static readonly string LogDir = @"C:\temp";
    private static readonly string LogPath = Path.Combine(LogDir, "sts2_aqua_log.txt");

    public static void Write(string text)
    {
        try
        {
            if (!Directory.Exists(LogDir))
            {
                Directory.CreateDirectory(LogDir);
            }

            File.AppendAllText(
                LogPath,
                DateTime.Now + " : " + text + Environment.NewLine
            );
        }
        catch
        {
        }
    }
}