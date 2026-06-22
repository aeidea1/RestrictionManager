using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using RestrictionManager.Dialogs;
using RestrictionManager.Localization;
using RestrictionManager.Models;
using RestrictionManager.Services;

namespace RestrictionManager
{
    public partial class MainWindow : Window
    {
        private readonly Dictionary<string, CheckBox> _checkBoxes = new();
        private readonly Dictionary<string, TextBlock> _descBlocks = new();
        private readonly Dictionary<string, TextBlock> _titleBlocks = new();
        private List<LocalUserInfo> _users = new();
        private LocalUserInfo? _selectedUser;
        private const string SearchPlaceholderRu = "🔍 Поиск ограничений...";
        private const string SearchPlaceholderEn = "🔍 Search restrictions...";

        public MainWindow()
        {
            InitializeComponent();
            StatusVersion.Text = "v" + UpdateService.CurrentVersion;
            BuildRestrictionCheckboxes();
            ApplyLocalization();
            LoadUsers();
            AuditLogService.Write("Приложение запущено.");
        }

        // ── Локализация ────────────────────────────────────────────────────────────────

        private void ApplyLocalization()
        {
            LblAccount.Text   = Strings.UserAccount;
            BtnRefresh.Content = Strings.RefreshList;
            BtnCreate.Content  = Strings.CreateAccount;
            BtnPassword.Content = Strings.ChangePassword;
            DemoteButton.Content = Strings.MakeStandard;
            LblTemplate.Text  = Strings.Template;
            BtnStudent.Content = Strings.Student;
            BtnTeacher.Content = Strings.Teacher;
            BtnImport.Content  = Strings.ImportProfile;
            BtnExport.Content  = Strings.ExportProfile;
            BtnHosts.Content   = Strings.HostsBlocker;
            LblApplyAll.Text   = Strings.ApplyToAllLabel;
            BtnApplyAll.Content = Strings.ApplyToAll;
            BtnApply.Content   = Strings.ApplySelected;
            BtnShow.Content    = Strings.ShowCurrent;
            BtnRemove.Content  = Strings.RemoveAll;
            BtnUpdate.Content  = Strings.CheckUpdates;
            BtnTheme.Content   = ThemeService.Current == Services.AppTheme.Light ? Strings.DarkTheme : Strings.LightTheme;
            BtnLang.Content    = Strings.Current == AppLanguage.RU ? "EN" : "RU";

            if (SearchBox.Text == SearchPlaceholderRu || SearchBox.Text == SearchPlaceholderEn)
                SearchBox.Text = Strings.Current == AppLanguage.RU ? SearchPlaceholderRu : SearchPlaceholderEn;

            RefreshAccountTypeUi();
            SetStatus(Strings.StatusReady);
        }

        private void BtnLang_Click(object sender, RoutedEventArgs e)
        {
            Strings.Current = Strings.Current == AppLanguage.RU ? AppLanguage.EN : AppLanguage.RU;
            BuildRestrictionCheckboxes();
            ApplyLocalization();
        }

        // ── Тема ───────────────────────────────────────────────────────────────────────

        private void BtnTheme_Click(object sender, RoutedEventArgs e)
        {
            ThemeService.Toggle();
            BtnTheme.Content = ThemeService.Current == Services.AppTheme.Dark ? Strings.LightTheme : Strings.DarkTheme;
        }

        // ── Список ограничений ────────────────────────────────────────────────────────

        private void BuildRestrictionCheckboxes()
        {
            // запоминаем текущее состояние галочек, если пересобираем после смены языка
            var prevState = _checkBoxes.ToDictionary(kv => kv.Key, kv => kv.Value.IsChecked == true);

            RestrictionsPanel.Children.Clear();
            _checkBoxes.Clear();
            _descBlocks.Clear();
            _titleBlocks.Clear();

            string? lastGroup = null;
            foreach (var def in RestrictionCatalog.All)
            {
                string group = def.Scope == RestrictionScope.Machine ? Strings.ForAllComputer : Strings.ForUser;
                if (group != lastGroup)
                {
                    RestrictionsPanel.Children.Add(new TextBlock
                    {
                        Text = $"── {group} ──────────────────────────",
                        Foreground = (Brush)FindResource("TextGroup"),
                        FontSize = 10,
                        Margin = new Thickness(0, lastGroup == null ? 0 : 8, 0, 4)
                    });
                    lastGroup = group;
                }

                var cb = new CheckBox
                {
                    Content = def.DisplayName,
                    Margin = new Thickness(0, 4, 0, 0),
                    FontWeight = FontWeights.SemiBold,
                    Foreground = (Brush)FindResource("TextPrimary"),
                    Tag = def.Id
                };
                if (prevState.TryGetValue(def.Id, out var wasChecked))
                    cb.IsChecked = wasChecked;

                var descBlock = new TextBlock
                {
                    Text = def.Description,
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = (Brush)FindResource("TextSecondary"),
                    FontSize = 11,
                    Margin = new Thickness(22, 0, 0, 4),
                    Tag = def.Id
                };

                _checkBoxes[def.Id] = cb;
                _descBlocks[def.Id] = descBlock;
                RestrictionsPanel.Children.Add(cb);
                RestrictionsPanel.Children.Add(descBlock);
            }
        }

        // ── Поиск ──────────────────────────────────────────────────────────────────────

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == SearchPlaceholderRu || SearchBox.Text == SearchPlaceholderEn)
            {
                SearchBox.Text = "";
                SearchBox.Foreground = (Brush)FindResource("TextPrimary");
            }
        }

        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                SearchBox.Text = Strings.Current == AppLanguage.RU ? SearchPlaceholderRu : SearchPlaceholderEn;
                SearchBox.Foreground = Brushes.Gray;
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_checkBoxes.Count == 0) return; // вызов до BuildRestrictionCheckboxes — игнорируем

            var query = SearchBox.Text.Trim().ToLowerInvariant();
            bool isPlaceholder = SearchBox.Text == SearchPlaceholderRu || SearchBox.Text == SearchPlaceholderEn;
            if (isPlaceholder) query = "";

            foreach (var def in RestrictionCatalog.All)
            {
                bool match = string.IsNullOrEmpty(query)
                    || def.DisplayName.ToLowerInvariant().Contains(query)
                    || def.Description.ToLowerInvariant().Contains(query);

                _checkBoxes[def.Id].Visibility = match ? Visibility.Visible : Visibility.Collapsed;
                _descBlocks[def.Id].Visibility = match ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        // ── Пользователи ───────────────────────────────────────────────────────────────

        private void LoadUsers()
        {
            SetStatus("Получаю список локальных учётных записей...");
            try
            {
                _users = UserAccountService.GetLocalUsers();
                UsersComboBox.ItemsSource = null;
                UsersComboBox.DisplayMemberPath = "Name";
                UsersComboBox.ItemsSource = _users;
                if (_users.Count > 0) UsersComboBox.SelectedIndex = 0;
                Log($"Найдено учётных записей: {_users.Count}");
                SetStatus(Strings.StatusReady);
            }
            catch (Exception ex) { Log("Ошибка: " + ex.Message); SetStatus("Ошибка"); }
        }

        private void RefreshUsersButton_Click(object sender, RoutedEventArgs e) => LoadUsers();

        private void UsersComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = UsersComboBox.SelectedItem as LocalUserInfo;
            RefreshAccountTypeUi();
            RefreshStatusButton_Click(sender, e);
        }

        private void RefreshAccountTypeUi()
        {
            if (_selectedUser == null)
            {
                AccountTypeText.Text = "Тип учётной записи: —";
                DemoteButton.IsEnabled = false;
                return;
            }
            AccountTypeText.Text = _selectedUser.IsAdministrator
                ? $"{Strings.StatusAdmin} — UAC позволяет обходить часть ограничений"
                : $"{Strings.StatusStandard} — системные файлы защищены";
            DemoteButton.IsEnabled = _selectedUser.IsAdministrator;
        }

        private void DemoteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;
            var r = MessageBox.Show($"Перевести «{_selectedUser.Name}» в обычные пользователи?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                UserAccountService.RemoveFromAdministrators(_selectedUser.Name);
                _selectedUser.IsAdministrator = false;
                RefreshAccountTypeUi();
                Log($"«{_selectedUser.Name}» переведён в обычные пользователи.");
                AuditLogService.Write("Понижен до обычного пользователя", _selectedUser.Name);
            }
            catch (Exception ex) { Log("Ошибка: " + ex.Message); }
        }

        private void CreateUserButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CreateUserDialog { Owner = this };
            if (dialog.ShowDialog() != true) return;
            try
            {
                Log($"Создаю учётную запись «{dialog.UserName}»...");
                UserAccountService.CreateUser(dialog.UserName, dialog.Password, dialog.IsAdministrator);
                Log($"Учётная запись «{dialog.UserName}» создана.");
                AuditLogService.Write($"Создана учётная запись (admin={dialog.IsAdministrator})", dialog.UserName);
                LoadUsers();
            }
            catch (Exception ex) { Log("Ошибка создания учётной записи: " + ex.Message); }
        }

        private void BtnPassword_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;
            var dlg = new ChangePasswordDialog { Owner = this, UserName = _selectedUser.Name };
            if (dlg.ShowDialog() != true) return;
            try
            {
                UserAccountService.RunPowerShell(
                    $"$sec = ConvertTo-SecureString '{dlg.NewPassword.Replace("'", "''")}' -AsPlainText -Force; " +
                    $"Set-LocalUser -Name '{_selectedUser.Name.Replace("'", "''")}' -Password $sec");
                Log($"Пароль для «{_selectedUser.Name}» изменён.");
                AuditLogService.Write("Пароль изменён", _selectedUser.Name);
            }
            catch (Exception ex) { Log("Ошибка смены пароля: " + ex.Message); }
        }

        // ── Шаблоны ────────────────────────────────────────────────────────────────────

        private void TemplateStudent_Click(object sender, RoutedEventArgs e) => ApplyTemplate("Ученик");
        private void TemplateTeacher_Click(object sender, RoutedEventArgs e) => ApplyTemplate("Учитель");

        private void ApplyTemplate(string templateName)
        {
            if (!RestrictionCatalog.Templates.TryGetValue(templateName, out var ids)) return;
            foreach (var (id, cb) in _checkBoxes)
                cb.IsChecked = ids.Contains(id);
            Log($"Шаблон «{templateName}» выбран. Нажмите «Применить выбранное» для сохранения.");
        }

        // ── Экспорт / импорт профилей ─────────────────────────────────────────────────

        private void ExportProfile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Title = "Сохранить профиль ограничений",
                Filter = "Профили Restriction Manager (*.rmprofile)|*.rmprofile",
                FileName = "profile"
            };
            if (dlg.ShowDialog() != true) return;

            var enabledIds = _checkBoxes.Where(kv => kv.Value.IsChecked == true).Select(kv => kv.Key).ToList();
            ProfileService.Export(dlg.FileName, System.IO.Path.GetFileNameWithoutExtension(dlg.FileName), enabledIds);
            Log($"Профиль сохранён: {dlg.FileName}");
            AuditLogService.Write($"Экспортирован профиль: {dlg.FileName}");
        }

        private void ImportProfile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Открыть профиль ограничений",
                Filter = "Профили Restriction Manager (*.rmprofile)|*.rmprofile"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                var profile = ProfileService.Import(dlg.FileName);
                foreach (var (id, cb) in _checkBoxes)
                    cb.IsChecked = profile.EnabledRestrictionIds.Contains(id);
                Log($"Профиль «{profile.ProfileName}» загружен (создан {profile.CreatedAt}). Нажмите «Применить выбранное».");
                AuditLogService.Write($"Импортирован профиль: {dlg.FileName}");
            }
            catch (Exception ex) { Log("Ошибка импорта: " + ex.Message); }
        }

        // ── Блокировка сайтов ──────────────────────────────────────────────────────────

        private void BtnHosts_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new HostsBlockerDialog { Owner = this };
            if (dlg.ShowDialog() == true)
            {
                Log("Список заблокированных сайтов обновлён (файл hosts).");
                AuditLogService.Write("Обновлён список заблокированных сайтов");
            }
        }

        // ── Применить ко всем ──────────────────────────────────────────────────────────

        private void ApplyToAll_Click(object sender, RoutedEventArgs e)
        {
            var enabledIds = _checkBoxes.Where(kv => kv.Value.IsChecked == true).Select(kv => kv.Key).ToList();
            var nonAdminUsers = _users.Where(u => !u.IsAdministrator).ToList();
            if (nonAdminUsers.Count == 0) { Log("Нет обычных пользователей для применения ограничений."); return; }

            var r = MessageBox.Show(
                $"Применить выбранные ограничения ко всем {nonAdminUsers.Count} обычным пользователям?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            Log($"Применяю ко всем пользователям ({nonAdminUsers.Count})...");
            try
            {
                var (ok, failed) = ProfileService.ApplyToAll(enabledIds, _users);
                if (enabledIds.Any(id => RestrictionCatalog.Find(id)?.RequiresReenforcement == true))
                    ScheduledTaskService.EnsureEnforcerTask();

                Log($"Готово: успешно — {ok}, с ошибками — {failed}.");
                AuditLogService.Write($"Применено ко всем: успешно={ok}, ошибок={failed}");
            }
            catch (Exception ex) { Log("Ошибка: " + ex.Message); }
        }

        // ── Применить / снять / статус ─────────────────────────────────────────────────

        private void RefreshStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;
            try
            {
                using var hive = RegistryHiveService.OpenUserHive(_selectedUser.Name);
                foreach (var def in RestrictionCatalog.All)
                {
                    var root = def.Scope == RestrictionScope.Machine ? Registry.LocalMachine : hive.Root;
                    _checkBoxes[def.Id].IsChecked = def.IsApplied(root);
                }
                Log($"Текущие ограничения для «{_selectedUser.Name}» считаны из реестра.");
            }
            catch (Exception ex) { Log("Ошибка чтения: " + ex.Message); }
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;
            try
            {
                var enabledIds = new List<string>();
                using var hive = RegistryHiveService.OpenUserHive(_selectedUser.Name);

                foreach (var def in RestrictionCatalog.All)
                {
                    var root = def.Scope == RestrictionScope.Machine ? Registry.LocalMachine : hive.Root;
                    bool wanted = _checkBoxes[def.Id].IsChecked == true;
                    if (wanted) { def.Apply(root); enabledIds.Add(def.Id); }
                    else          def.Remove(root);
                }

                ConfigService.SetUserRestrictions(_selectedUser.Name, enabledIds);

                if (enabledIds.Any(id => RestrictionCatalog.Find(id)?.RequiresReenforcement == true))
                {
                    ScheduledTaskService.EnsureEnforcerTask();
                    Log("Зарегистрирована фоновая задача для удержания нестойких ограничений.");
                }

                Log($"Изменения применены для «{_selectedUser.Name}».");
                AuditLogService.Write($"Применены ограничения: {string.Join(", ", enabledIds)}", _selectedUser.Name);
                SetStatus($"Применено {enabledIds.Count} ограничений для {_selectedUser.Name}");
            }
            catch (Exception ex) { Log("Ошибка применения: " + ex.Message); }
        }

        private void RemoveAllButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var cb in _checkBoxes.Values) cb.IsChecked = false;
            ApplyButton_Click(sender, e);
        }

        // ── Журнал ─────────────────────────────────────────────────────────────────────

        private void BtnAudit_Click(object sender, RoutedEventArgs e)
        {
            var text = AuditLogService.ReadAll();
            var w = new Window
            {
                Title = "Журнал действий — " + AuditLogService.GetPath(),
                Width = 600,
                Height = 450,
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            w.Content = new TextBox
            {
                Text = text,
                IsReadOnly = true,
                TextWrapping = TextWrapping.NoWrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Padding = new Thickness(8)
            };
            w.ShowDialog();
        }

        // ── Обновления ─────────────────────────────────────────────────────────────────

        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            BtnUpdate.IsEnabled = false;
            SetStatus("Проверка обновлений...");
            try
            {
                var info = await UpdateService.CheckAsync();
                if (info.Error != null)
                {
                    Log($"{Strings.UpdateError} ({info.Error})");
                }
                else if (info.UpdateAvailable)
                {
                    Log($"{Strings.UpdateAvailable} {info.LatestVersion} (у вас {info.CurrentVersion})");
                    var r = MessageBox.Show(
                        $"{Strings.UpdateAvailable} {info.LatestVersion}\n\n{Strings.UpdateDownload}?",
                        "Restriction Manager", MessageBoxButton.YesNo, MessageBoxImage.Information);
                    if (r == MessageBoxResult.Yes)
                        Process_OpenUrl(info.ReleaseUrl);
                }
                else
                {
                    Log(Strings.UpdateCurrent);
                }
            }
            finally
            {
                BtnUpdate.IsEnabled = true;
                SetStatus(Strings.StatusReady);
            }
        }

        private static void Process_OpenUrl(string url)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch { /* игнорируем */ }
        }

        // ── Утилиты ────────────────────────────────────────────────────────────────────

        private void Log(string message)
        {
            LogTextBox.Text += $"[{DateTime.Now:HH:mm:ss}] {message}\n";
            LogTextBox.ScrollToEnd();
        }

        private void SetStatus(string text) => StatusBar.Text = text;
    }
}
