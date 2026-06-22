using System.Diagnostics;

namespace RestrictionManager.Services
{
    public static class ScheduledTaskService
    {
        public const string TaskName = "RestrictionManagerEnforcer";

        /// <summary>
        /// Создаёт (или обновляет) задачи планировщика, которые запускают
        /// RestrictionManager.exe --enforce при входе любого пользователя и затем каждые 30 минут.
        /// Выполняются от имени SYSTEM, поэтому работают независимо от того, кто сейчас вошёл.
        /// </summary>
        public static void EnsureEnforcerTask()
        {
            string exePath = Process.GetCurrentProcess().MainModule!.FileName;

            RunCmd($"schtasks /Create /TN \"{TaskName}\" " +
                   $"/TR \"\\\"{exePath}\\\" --enforce\" /SC ONLOGON /RU SYSTEM /RL HIGHEST /F");

            RunCmd($"schtasks /Create /TN \"{TaskName}_Timer\" " +
                   $"/TR \"\\\"{exePath}\\\" --enforce\" /SC MINUTE /MO 30 /RU SYSTEM /RL HIGHEST /F");
        }

        private static void RunCmd(string args)
        {
            var psi = new ProcessStartInfo("cmd.exe")
            {
                Arguments = "/c " + args,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var p = Process.Start(psi)!;
            p.WaitForExit();
        }
    }
}
