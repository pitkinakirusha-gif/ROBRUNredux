using System;
using System.Diagnostics;
using System.IO;

namespace ROBRUNRedux
{
    public static class GameLauncher
    {
        public static bool TryLaunchRobRun()
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = "steam://rungameid/4917110", UseShellExecute = true });
                return true;
            }
            catch { }

            try
            {
                string[] candidates =
                {
                    @"C:\Program Files (x86)\Steam\steamapps\common\ROB RUN\ROB_RUN.exe",
                    @"C:\Program Files\Steam\steamapps\common\ROB RUN\ROB_RUN.exe"
                };
                foreach (var c in candidates)
                {
                    if (File.Exists(c))
                    {
                        Process.Start(new ProcessStartInfo { FileName = c, UseShellExecute = true });
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }
    }
}
