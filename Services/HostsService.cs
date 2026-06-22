using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RestrictionManager.Services
{
    public static class HostsService
    {
        private static readonly string HostsPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
                         @"drivers\etc\hosts");

        private const string Marker = "# RestrictionManager";

        public static List<string> GetBlockedDomains()
        {
            var result = new List<string>();
            if (!File.Exists(HostsPath)) return result;

            foreach (var line in File.ReadAllLines(HostsPath))
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith(Marker + ":")) // наша строка
                {
                    // формат: "0.0.0.0 domain.com # RestrictionManager: domain.com"
                    var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                        result.Add(parts[1]);
                }
            }
            return result;
        }

        public static void SetBlockedDomains(List<string> domains)
        {
            var lines = File.Exists(HostsPath)
                ? File.ReadAllLines(HostsPath).ToList()
                : new List<string>();

            // Удаляем старые наши строки
            lines.RemoveAll(l => l.Contains(Marker));

            // Добавляем новые
            if (domains.Count > 0)
            {
                lines.Add("");
                lines.Add($"{Marker} — начало блокировки");
                foreach (var d in domains.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    var clean = d.Trim().ToLowerInvariant()
                                 .Replace("https://", "").Replace("http://", "").TrimEnd('/');
                    if (string.IsNullOrWhiteSpace(clean)) continue;
                    lines.Add($"0.0.0.0 {clean} {Marker}: {clean}");
                    lines.Add($"0.0.0.0 www.{clean} {Marker}: www.{clean}");
                }
                lines.Add($"{Marker} — конец блокировки");
            }

            File.WriteAllLines(HostsPath, lines);
            // Сбрасываем кэш DNS
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("ipconfig")
            {
                Arguments = "/flushdns",
                UseShellExecute = false,
                CreateNoWindow = true
            })?.WaitForExit();
        }
    }
}
