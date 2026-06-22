using System;
using System.IO;
using RestrictionManager.Models;

namespace RestrictionManager.Services
{
    public static class EnforcerService
    {
        public static readonly string LogPath = Path.Combine(ConfigService.ConfigDir, "enforcer.log");

        public static void RunSilent()
        {
            Directory.CreateDirectory(ConfigService.ConfigDir);
            var config = ConfigService.Load();

            foreach (var userConfig in config.Users)
            {
                try
                {
                    using var hive = RegistryHiveService.OpenUserHive(userConfig.UserName);
                    foreach (var id in userConfig.EnabledRestrictionIds)
                    {
                        var def = RestrictionCatalog.Find(id);
                        if (def == null) continue;
                        if (def.Scope != RestrictionScope.PerUser) continue;
                        if (!def.RequiresReenforcement) continue; // остальное Windows и так держит сама (политика)
                        def.Apply(hive.Root);
                    }
                    File.AppendAllText(LogPath, $"{DateTime.Now}: OK для {userConfig.UserName}\n");
                }
                catch (Exception ex)
                {
                    File.AppendAllText(LogPath, $"{DateTime.Now}: Ошибка для {userConfig.UserName}: {ex.Message}\n");
                }
            }
        }
    }
}
