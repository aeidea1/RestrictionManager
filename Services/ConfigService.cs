using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using RestrictionManager.Models;

namespace RestrictionManager.Services
{
    public static class ConfigService
    {
        public static readonly string ConfigDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "RestrictionManager");

        public static readonly string ConfigPath = Path.Combine(ConfigDir, "config.json");

        public static AppConfig Load()
        {
            try
            {
                if (!File.Exists(ConfigPath)) return new AppConfig();
                var json = File.ReadAllText(ConfigPath);
                return JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
            }
            catch
            {
                return new AppConfig();
            }
        }

        public static void Save(AppConfig config)
        {
            Directory.CreateDirectory(ConfigDir);
            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigPath, json);
        }

        public static void SetUserRestrictions(string userName, List<string> restrictionIds)
        {
            var config = Load();
            var existing = config.Users.Find(u => u.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                existing = new UserConfig { UserName = userName };
                config.Users.Add(existing);
            }
            existing.EnabledRestrictionIds = restrictionIds;
            Save(config);
        }
    }
}
