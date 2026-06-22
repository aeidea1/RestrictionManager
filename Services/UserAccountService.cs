using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace RestrictionManager.Services
{
    public class LocalUserInfo
    {
        public string Name { get; set; } = "";
        public string SID  { get; set; } = "";
        public bool Enabled { get; set; }
        public bool IsAdministrator { get; set; }
    }

    public static class UserAccountService
    {
        // Суффиксы RID встроенных системных учёток — одинаковы на ЛЮБОЙ локализации Windows.
        // -500 = Administrator/Администратор
        // -501 = Guest/Гость
        // -503 = DefaultAccount
        // -504 = WDAGUtilityAccount
        private static readonly HashSet<string> _systemRids = new() { "-500", "-501", "-503", "-504" };

        private static bool IsSystemAccount(string sid)
        {
            foreach (var rid in _systemRids)
                if (sid.EndsWith(rid, StringComparison.Ordinal)) return true;
            return false;
        }

        public static List<LocalUserInfo> GetLocalUsers()
        {
            var result = new List<LocalUserInfo>();
            // Фильтрация по SID-суффиксу — работает независимо от языка системы.
            var json = RunPowerShell(
                "Get-LocalUser | " +
                "Select-Object Name, @{N='SID';E={$_.SID.Value}}, Enabled | ConvertTo-Json"
            );
            if (string.IsNullOrWhiteSpace(json)) return result;

            using var doc = JsonDocument.Parse(json);
            foreach (var el in Enumerate(doc.RootElement))
            {
                var name    = el.GetProperty("Name").GetString()    ?? "";
                var sid     = el.GetProperty("SID").GetString()     ?? "";
                var enabled = el.GetProperty("Enabled").GetBoolean();

                if (IsSystemAccount(sid)) continue; // пропускаем системные учётки

                var info = new LocalUserInfo { Name = name, SID = sid, Enabled = enabled };
                info.IsAdministrator = IsMemberOfAdministrators(name);
                result.Add(info);
            }
            return result;
        }

        private static IEnumerable<JsonElement> Enumerate(JsonElement root)
        {
            if (root.ValueKind == JsonValueKind.Array)
                foreach (var el in root.EnumerateArray()) yield return el;
            else if (root.ValueKind == JsonValueKind.Object)
                yield return root;
        }

        public static bool IsMemberOfAdministrators(string userName)
        {
            var u = EscapePs(userName);
            var output = RunPowerShell(
                $"$m = Get-LocalGroupMember -Group 'Administrators' -ErrorAction SilentlyContinue | " +
                $"Where-Object {{ $_.Name -like \"*\\{u}\" -or $_.Name -eq '{u}' }}; " +
                $"if ($m) {{ 'True' }} else {{ 'False' }}"
            );
            return output.Trim().Equals("True", StringComparison.OrdinalIgnoreCase);
        }

        public static void RemoveFromAdministrators(string userName)
        {
            var u = EscapePs(userName);
            RunPowerShell($"Remove-LocalGroupMember -Group 'Administrators' -Member '{u}' -ErrorAction SilentlyContinue");
        }

        public static void AddToAdministrators(string userName)
        {
            var u = EscapePs(userName);
            RunPowerShell($"Add-LocalGroupMember -Group 'Administrators' -Member '{u}' -ErrorAction SilentlyContinue");
        }

        public static void CreateUser(string userName, string password, bool asAdministrator)
        {
            var u = EscapePs(userName);
            var p = EscapePs(password);

            RunPowerShell(
                $"$sec = ConvertTo-SecureString '{p}' -AsPlainText -Force; " +
                $"if (-not (Get-LocalUser -Name '{u}' -ErrorAction SilentlyContinue)) " +
                $"{{ New-LocalUser -Name '{u}' -Password $sec -PasswordNeverExpires -AccountNeverExpires }} " +
                $"else {{ Set-LocalUser -Name '{u}' -Password $sec }}"
            );

            if (asAdministrator) AddToAdministrators(userName);
            else                 RemoveFromAdministrators(userName);

            ProfileInitializer.EnsureProfileCreated(userName, password);
        }

        private static string EscapePs(string s) => s.Replace("'", "''");

        public static string RunPowerShell(string command)
        {
            var psi = new ProcessStartInfo("powershell.exe")
            {
                UseShellExecute        = false,
                RedirectStandardOutput = true,
                RedirectStandardError  = true,
                CreateNoWindow         = true,
                // Принудительно UTF-8, чтобы кириллические имена не превращались в кракозябры
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding  = Encoding.UTF8,
            };
            psi.ArgumentList.Add("-NoProfile");
            psi.ArgumentList.Add("-NonInteractive");
            psi.ArgumentList.Add("-ExecutionPolicy");
            psi.ArgumentList.Add("Bypass");
            psi.ArgumentList.Add("-Command");
            // [Console]::OutputEncoding задаём внутри самого PowerShell — двойная страховка
            psi.ArgumentList.Add("[Console]::OutputEncoding = [System.Text.Encoding]::UTF8; " + command);

            using var process = Process.Start(psi)!;
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return output;
        }
    }
}
