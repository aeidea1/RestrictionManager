using System;
using System.IO;

namespace RestrictionManager.Services
{
    /// <summary>
    /// Постоянный журнал действий — что, когда и для кого изменялось.
    /// Хранится в C:\ProgramData\RestrictionManager\audit.log
    /// </summary>
    public static class AuditLogService
    {
        private static readonly string _path =
            Path.Combine(ConfigService.ConfigDir, "audit.log");

        public static void Write(string message, string? userName = null)
        {
            try
            {
                Directory.CreateDirectory(ConfigService.ConfigDir);
                var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]" +
                           (userName != null ? $" [{userName}]" : "") +
                           $" {message}";
                File.AppendAllText(_path, line + Environment.NewLine);
            }
            catch { /* не критично — не ломаем основной поток */ }
        }

        public static string ReadAll()
        {
            try { return File.Exists(_path) ? File.ReadAllText(_path) : "(журнал пуст)"; }
            catch { return "(не удалось прочитать журнал)"; }
        }

        public static string GetPath() => _path;
    }
}
