using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;
using RestrictionManager.Models;

namespace RestrictionManager.Services
{
    public class RestrictionProfile
    {
        public string ProfileName { get; set; } = "";
        public string CreatedAt   { get; set; } = "";
        public List<string> EnabledRestrictionIds { get; set; } = new();
    }

    public static class ProfileService
    {
        /// <summary>Сохраняет текущий набор включённых ограничений в .rmprofile (JSON).</summary>
        public static void Export(string filePath, string profileName, List<string> enabledIds)
        {
            var profile = new RestrictionProfile
            {
                ProfileName = profileName,
                CreatedAt   = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                EnabledRestrictionIds = enabledIds
            };
            var json = JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        /// <summary>Загружает профиль из .rmprofile файла и возвращает список ID ограничений.</summary>
        public static RestrictionProfile Import(string filePath)
        {
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<RestrictionProfile>(json)
                   ?? throw new InvalidOperationException("Некорректный файл профиля.");
        }

        /// <summary>
        /// Применяет набор ограничений сразу ко всем пользователям из config,
        /// кроме тех, кто является администратором (чтобы не заблокировать самого себя).
        /// </summary>
        public static (int ok, int failed) ApplyToAll(List<string> restrictionIds, List<LocalUserInfo> users)
        {
            int ok = 0, failed = 0;
            foreach (var user in users)
            {
                if (user.IsAdministrator) continue; // не трогаем администраторов
                try
                {
                    using var hive = RegistryHiveService.OpenUserHive(user.Name);
                    foreach (var def in RestrictionCatalog.All)
                    {
                        var root = def.Scope == RestrictionScope.Machine
                            ? Registry.LocalMachine
                            : hive.Root;

                        if (restrictionIds.Contains(def.Id)) def.Apply(root);
                        else                                  def.Remove(root);
                    }
                    ConfigService.SetUserRestrictions(user.Name, restrictionIds);
                    ok++;
                }
                catch
                {
                    failed++;
                }
            }
            return (ok, failed);
        }
    }
}
