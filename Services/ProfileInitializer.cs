using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace RestrictionManager.Services
{
    /// <summary>
    /// Сразу после New-LocalUser профиля (папки C:\Users\Имя и NTUSER.DAT) ещё не существует —
    /// он создаётся только при первом входе пользователя в систему. Чтобы можно было сразу
    /// настроить ограничения, не дожидаясь, пока ученик физически войдёт под своей учёткой,
    /// здесь создаётся одноразовая задача планировщика "от имени" этого пользователя
    /// (cmd /c exit), что заставляет Windows создать профиль, после чего задача удаляется.
    /// </summary>
    public static class ProfileInitializer
    {
        public static bool EnsureProfileCreated(string userName, string password, int timeoutSeconds = 30)
        {
            var profilePath = RegistryHiveService.GetProfilePathByUserName(userName);
            if (profilePath != null && File.Exists(Path.Combine(profilePath, "NTUSER.DAT")))
                return true; // профиль уже существует

            string taskName = "RM_ProfileInit_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            try
            {
                RunCmd($"schtasks /Create /TN \"{taskName}\" /TR \"cmd.exe /c exit\" " +
                       $"/SC ONCE /ST 23:59 /RU \"{userName}\" /RP \"{password}\" /F /RL LIMITED");
                RunCmd($"schtasks /Run /TN \"{taskName}\"");

                var sw = Stopwatch.StartNew();
                while (sw.Elapsed.TotalSeconds < timeoutSeconds)
                {
                    profilePath = RegistryHiveService.GetProfilePathByUserName(userName);
                    if (profilePath != null && File.Exists(Path.Combine(profilePath, "NTUSER.DAT")))
                        return true;
                    Thread.Sleep(1000);
                }
                return false;
            }
            finally
            {
                RunCmd($"schtasks /Delete /TN \"{taskName}\" /F");
            }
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
