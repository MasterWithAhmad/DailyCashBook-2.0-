using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DailyCashBook.Helpers
{
    public static class ActivityLogger
    {
        private static readonly string _logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "activity.log");

        public static void Log(string message)
        {
            try
            {
                var dir = Path.GetDirectoryName(_logFile);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.AppendAllText(_logFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
            }
            catch
            {
                // ignore any logging errors to avoid breaking app
            }
        }

        public static List<string> ReadRecent(int maxLines = 200)
        {
            try
            {
                if (!File.Exists(_logFile))
                    return new List<string>();

                var lines = File.ReadAllLines(_logFile);
                if (lines.Length <= maxLines)
                    return lines.ToList();

                return lines.Skip(lines.Length - maxLines).ToList();
            }
            catch
            {
                return new List<string>();
            }
        }
    }
}
