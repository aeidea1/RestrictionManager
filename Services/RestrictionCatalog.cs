using System.Collections.Generic;
using Microsoft.Win32;
using RestrictionManager.Models;

namespace RestrictionManager.Services
{
    public static class RestrictionCatalog
    {
        public const string RecycleBinGuid = "{645FF040-5081-101B-9F08-00AA002F954E}";

        public static readonly List<RestrictionDefinition> All = new()
        {
            // ── Рабочий стол ───────────────────────────────────────────────────────────
            new("wallpaper",
                "Запрет смены обоев рабочего стола",
                "Пользователь не может изменить фоновый рисунок рабочего стола.",
                RestrictionScope.PerUser, false,
                r => RegistryHelpers.SetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\ActiveDesktop", "NoChangingWallPaper", 1),
                r => RegistryHelpers.DeleteValue(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\ActiveDesktop", "NoChangingWallPaper"),
                r => RegistryHelpers.GetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\ActiveDesktop", "NoChangingWallPaper") == 1),

            new("recyclebin",
                "Защита иконки «Корзина» на рабочем столе",
                "Не даёт убрать значок «Корзина». Переустанавливается фоновой задачей при каждом входе и каждые 30 минут.",
                RestrictionScope.PerUser, true,
                r => RegistryHelpers.SetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel", RecycleBinGuid, 0),
                r => RegistryHelpers.DeleteValue(r!, @"Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel", RecycleBinGuid),
                r => RegistryHelpers.GetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel", RecycleBinGuid) == 0),

            // ── Системные инструменты ──────────────────────────────────────────────────
            new("cmd",
                "Запрет командной строки (cmd.exe)",
                "Блокирует запуск cmd.exe и выполнение .bat/.cmd сценариев.",
                RestrictionScope.PerUser, false,
                r => RegistryHelpers.SetDword(r!, @"Software\Policies\Microsoft\Windows\System", "DisableCMD", 1),
                r => RegistryHelpers.DeleteValue(r!, @"Software\Policies\Microsoft\Windows\System", "DisableCMD"),
                r => RegistryHelpers.GetDword(r!, @"Software\Policies\Microsoft\Windows\System", "DisableCMD") == 1),

            new("regedit",
                "Запрет редактора реестра (regedit.exe)",
                "Блокирует запуск regedit.exe для этого пользователя.",
                RestrictionScope.PerUser, false,
                r => RegistryHelpers.SetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\System", "DisableRegistryTools", 1),
                r => RegistryHelpers.DeleteValue(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\System", "DisableRegistryTools"),
                r => RegistryHelpers.GetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\System", "DisableRegistryTools") == 1),

            new("taskmgr",
                "Запрет диспетчера задач",
                "Блокирует запуск Диспетчера задач (в т.ч. через Ctrl+Shift+Esc).",
                RestrictionScope.PerUser, false,
                r => RegistryHelpers.SetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\System", "DisableTaskMgr", 1),
                r => RegistryHelpers.DeleteValue(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\System", "DisableTaskMgr"),
                r => RegistryHelpers.GetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\System", "DisableTaskMgr") == 1),

            new("controlpanel",
                "Запрет панели управления и приложения «Параметры»",
                "Скрывает и блокирует доступ к Панели управления и Параметрам Windows.",
                RestrictionScope.PerUser, false,
                r =>
                {
                    RegistryHelpers.SetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoControlPanel", 1);
                    RegistryHelpers.SetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoWindowsUpdate", 1);
                },
                r =>
                {
                    RegistryHelpers.DeleteValue(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoControlPanel");
                    RegistryHelpers.DeleteValue(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoWindowsUpdate");
                },
                r => RegistryHelpers.GetDword(r!, @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoControlPanel") == 1),

            new("screenlock",
                "Автоблокировка экрана через 5 минут",
                "Включает заставку с требованием пароля. Экран блокируется после 5 минут бездействия.",
                RestrictionScope.PerUser, false,
                r =>
                {
                    const string key = @"Software\Policies\Microsoft\Windows\Control Panel\Desktop";
                    RegistryHelpers.SetString(r!, key, "ScreenSaveActive",     "1");
                    RegistryHelpers.SetString(r!, key, "ScreenSaveTimeOut",    "300");
                    RegistryHelpers.SetString(r!, key, "ScreenSaverIsSecure",  "1");
                },
                r =>
                {
                    const string key = @"Software\Policies\Microsoft\Windows\Control Panel\Desktop";
                    RegistryHelpers.DeleteValue(r!, key, "ScreenSaveActive");
                    RegistryHelpers.DeleteValue(r!, key, "ScreenSaveTimeOut");
                    RegistryHelpers.DeleteValue(r!, key, "ScreenSaverIsSecure");
                },
                r => RegistryHelpers.GetString(r!, @"Software\Policies\Microsoft\Windows\Control Panel\Desktop", "ScreenSaveActive") == "1"),

            // ── Установка программ ─────────────────────────────────────────────────────
            new("appinstall",
                "Установка приложений только из Microsoft Store  [на весь компьютер]",
                "Ограничивает источник установки Store-приложений и winget.",
                RestrictionScope.Machine, false,
                r =>
                {
                    RegistryHelpers.SetDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControlEnabled", 1);
                    RegistryHelpers.SetString(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControl", "StoreOnly");
                },
                r =>
                {
                    RegistryHelpers.DeleteValue(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControlEnabled");
                    RegistryHelpers.DeleteValue(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControl");
                },
                r => RegistryHelpers.GetString(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControl") == "StoreOnly"),

            // ── USB / съёмные носители ─────────────────────────────────────────────────
            new("usb_write",
                "Запрет записи на USB-флешки и съёмные диски  [на весь компьютер]",
                "Можно читать с флешек, но нельзя записывать. Снижает риск утечки данных и заноса вирусов.",
                RestrictionScope.Machine, false,
                r =>
                {
                    RegistryHelpers.SetDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices\{53f5630d-b6bf-11d0-94f2-00a0c91efb8b}", "Deny_Write", 1);
                    RegistryHelpers.SetDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices", "Deny_Write", 1);
                },
                r =>
                {
                    RegistryHelpers.DeleteValue(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices\{53f5630d-b6bf-11d0-94f2-00a0c91efb8b}", "Deny_Write");
                    RegistryHelpers.DeleteValue(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices", "Deny_Write");
                },
                r => RegistryHelpers.GetDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices", "Deny_Write") == 1),

            new("usb_autorun",
                "Запрет автозапуска с USB и CD/DVD  [на весь компьютер]",
                "Отключает AutoRun и AutoPlay для всех съёмных устройств. Защита от вирусов-авторанов.",
                RestrictionScope.Machine, false,
                r =>
                {
                    RegistryHelpers.SetDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoDriveTypeAutoRun", 255);
                    RegistryHelpers.SetDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Explorer", "NoAutoplayfornonVolume", 1);
                },
                r =>
                {
                    RegistryHelpers.DeleteValue(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoDriveTypeAutoRun");
                    RegistryHelpers.DeleteValue(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Explorer", "NoAutoplayfornonVolume");
                },
                r => RegistryHelpers.GetDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoDriveTypeAutoRun") == 255),
        };

        public static RestrictionDefinition? Find(string id) => All.Find(r => r.Id == id);

        public static readonly Dictionary<string, List<string>> Templates = new()
        {
            ["Ученик"]  = new() { "wallpaper", "recyclebin", "cmd", "regedit", "taskmgr", "controlpanel", "screenlock", "appinstall", "usb_write", "usb_autorun" },
            ["Учитель"] = new() { "wallpaper", "recyclebin", "screenlock", "usb_autorun" },
        };
    }
}
