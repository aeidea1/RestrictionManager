namespace RestrictionManager.Localization
{
    public enum AppLanguage { RU, EN }

    public static class Strings
    {
        public static AppLanguage Current { get; set; } = AppLanguage.RU;
        private static string G(string ru, string en) => Current == AppLanguage.RU ? ru : en;

        // Главное окно
        public static string UserAccount     => G("Учётная запись:", "Account:");
        public static string RefreshList     => G("Обновить список", "Refresh list");
        public static string CreateAccount   => G("Создать учётную запись...", "Create account...");
        public static string ChangePassword  => G("Сменить пароль", "Change password");
        public static string MakeStandard    => G("Сделать обычным пользователем", "Make standard user");
        public static string Template        => G("Шаблон:", "Template:");
        public static string Student         => G("👨‍🎓 Ученик", "👨‍🎓 Student");
        public static string Teacher         => G("👩‍🏫 Учитель", "👩‍🏫 Teacher");
        public static string ImportProfile   => G("📥 Импорт профиля", "📥 Import profile");
        public static string ExportProfile   => G("📤 Экспорт профиля", "📤 Export profile");
        public static string ApplyToAllLabel => G("⚡ Применить текущие галочки ко ВСЕМ обычным пользователям:",
                                                   "⚡ Apply current selections to ALL standard users:");
        public static string ApplyToAll      => G("Применить ко всем", "Apply to all");
        public static string SearchHint      => G("🔍 Поиск ограничений...", "🔍 Search restrictions...");
        public static string ApplySelected   => G("✅ Применить выбранное", "✅ Apply selected");
        public static string ShowCurrent     => G("🔍 Текущие ограничения", "🔍 Show restrictions");
        public static string RemoveAll       => G("❌ Снять все", "❌ Remove all");
        public static string HostsBlocker    => G("🌐 Блокировка сайтов", "🌐 Block websites");
        public static string CheckUpdates    => G("Проверить обновления", "Check updates");
        public static string ForAllComputer  => G("На весь компьютер", "Machine-wide");
        public static string ForUser         => G("Для выбранного пользователя", "For selected user");
        public static string DarkTheme       => G("🌙 Тёмная", "🌙 Dark");
        public static string LightTheme      => G("☀️ Светлая", "☀️ Light");

        // Диалог смены пароля
        public static string DlgNewPassword  => G("Новый пароль:", "New password:");
        public static string DlgConfirm      => G("Подтверждение:", "Confirm:");
        public static string DlgSave         => G("Сохранить", "Save");
        public static string DlgCancel       => G("Отмена", "Cancel");
        public static string DlgPassMismatch => G("Пароли не совпадают.", "Passwords do not match.");
        public static string DlgPassEmpty    => G("Пароль не может быть пустым.", "Password cannot be empty.");

        // Диалог блокировки сайтов
        public static string HostsDlgTitle   => G("Блокировка сайтов (hosts)", "Website blocker (hosts)");
        public static string HostsAdd        => G("Добавить", "Add");
        public static string HostsRemove     => G("Удалить выбранный", "Remove selected");
        public static string HostsSave       => G("Сохранить", "Save");
        public static string HostsHint       => G("Введите домен, например: vk.com", "Enter domain, e.g.: example.com");

        // Статусная строка
        public static string StatusReady     => G("Готово", "Ready");
        public static string StatusAdmin     => G("⚠ Администратор", "⚠ Administrator");
        public static string StatusStandard  => G("✔ Обычный пользователь", "✔ Standard user");

        // Обновления
        public static string UpdateAvailable => G("Доступна новая версия:", "New version available:");
        public static string UpdateCurrent   => G("Версия актуальна.", "Version is up to date.");
        public static string UpdateError     => G("Не удалось проверить обновления.", "Could not check for updates.");
        public static string UpdateDownload  => G("Скачать обновление", "Download update");
    }
}
