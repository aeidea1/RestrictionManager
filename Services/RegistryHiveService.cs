using System;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using Microsoft.Win32;

namespace RestrictionManager.Services
{
    /// <summary>
    /// Держит открытый куст реестра пользователя (аналог HKEY_CURRENT_USER именно для него),
    /// и при необходимости корректно выгружает его (reg unload) при Dispose.
    /// </summary>
    public class UserHiveHandle : IDisposable
    {
        public RegistryKey Root { get; }
        private readonly bool _loadedByUs;
        private readonly string? _tempKeyName;

        public UserHiveHandle(RegistryKey root, bool loadedByUs, string? tempKeyName)
        {
            Root = root;
            _loadedByUs = loadedByUs;
            _tempKeyName = tempKeyName;
        }

        public void Dispose()
        {
            Root.Dispose();
            if (_loadedByUs && _tempKeyName != null)
            {
                // .NET может ещё держать внутренние хендлы в куст — даём сборщику мусора шанс их закрыть
                // перед выгрузкой, иначе reg unload завершится с ошибкой "доступ занят".
                GC.Collect();
                GC.WaitForPendingFinalizers();
                RunCmd($"reg unload HKU\\{_tempKeyName}");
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

    public static class RegistryHiveService
    {
        public static string GetSid(string userName)
        {
            var account = new NTAccount(userName);
            var sid = (SecurityIdentifier)account.Translate(typeof(SecurityIdentifier));
            return sid.Value;
        }

        public static string? GetProfilePath(string sid)
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                $@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList\{sid}");
            return key?.GetValue("ProfileImagePath") as string;
        }

        public static string? GetProfilePathByUserName(string userName)
        {
            try
            {
                return GetProfilePath(GetSid(userName));
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Открывает корень реестра нужного пользователя: если он сейчас вошёл в систему — берёт уже
        /// загруженный куст, если нет — временно подгружает его NTUSER.DAT (офлайн), как это делает GPO.
        /// </summary>
        public static UserHiveHandle OpenUserHive(string userName)
        {
            var sid = GetSid(userName);

            var alreadyLoaded = Registry.Users.OpenSubKey(sid, writable: true);
            if (alreadyLoaded != null)
            {
                return new UserHiveHandle(alreadyLoaded, loadedByUs: false, tempKeyName: null);
            }

            var profilePath = GetProfilePath(sid)
                ?? throw new InvalidOperationException(
                    "Профиль пользователя не найден. Пользователь должен быть создан через эту программу " +
                    "(она сама инициализирует профиль) или хотя бы один раз войти в систему.");

            var ntUserDat = Path.Combine(profilePath, "NTUSER.DAT");
            if (!File.Exists(ntUserDat))
                throw new InvalidOperationException($"Файл профиля не найден: {ntUserDat}");

            var tempKeyName = "RM_" + sid.Replace("-", "_");
            RunCmd($"reg load HKU\\{tempKeyName} \"{ntUserDat}\"");

            var loaded = Registry.Users.OpenSubKey(tempKeyName, writable: true)
                ?? throw new InvalidOperationException("Не удалось загрузить куст реестра пользователя.");

            return new UserHiveHandle(loaded, loadedByUs: true, tempKeyName: tempKeyName);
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
            string err = p.StandardError.ReadToEnd();
            p.WaitForExit();
            if (p.ExitCode != 0)
                throw new InvalidOperationException("Команда reg завершилась с ошибкой: " + err);
        }
    }
}
