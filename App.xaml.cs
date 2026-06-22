using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using RestrictionManager.Services;

namespace RestrictionManager
{
    public partial class App : Application
    {
        private static readonly string CrashLogPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "RestrictionManager_crash.log");

        protected override void OnStartup(StartupEventArgs e)
        {
            // Глобальные перехватчики — если что-то упадёт, человек увидит окно с текстом
            // ошибки и файл на рабочем столе, вместо того чтобы приложение тихо закрылось.
            AppDomain.CurrentDomain.UnhandledException += (s, args) =>
                HandleCrash(args.ExceptionObject as Exception, "AppDomain.UnhandledException");

            DispatcherUnhandledException += (s, args) =>
            {
                HandleCrash(args.Exception, "DispatcherUnhandledException");
                args.Handled = true; // не даём процессу мгновенно умереть без следа
            };

            TaskScheduler.UnobservedTaskException += (s, args) =>
            {
                HandleCrash(args.Exception, "UnobservedTaskException");
                args.SetObserved();
            };

            // Скрытый режим: вызывается по расписанию (вход пользователя / каждые 30 минут),
            // просто переустанавливает значения и выходит, без окна.
            if (e.Args.Length > 0 && e.Args[0].Equals("--enforce", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    EnforcerService.RunSilent();
                }
                catch (Exception ex)
                {
                    SafeAppendLog(EnforcerService.LogPath, $"{DateTime.Now}: ОШИБКА {ex}\n");
                }
                Shutdown();
                return;
            }

            try
            {
                base.OnStartup(e);
            }
            catch (Exception ex)
            {
                HandleCrash(ex, "OnStartup");
            }
        }

        private void HandleCrash(Exception? ex, string source)
        {
            try
            {
                var text = $"{DateTime.Now}: [{source}]\n{ex}\n\n";
                File.AppendAllText(CrashLogPath, text);

                MessageBox.Show(
                    $"Произошла ошибка в Restriction Manager:\n\n{ex?.Message}\n\n" +
                    $"Подробности сохранены в файл:\n{CrashLogPath}\n\n" +
                    "Пришлите содержимое этого файла разработчику.",
                    "Restriction Manager — ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch
            {
                // если даже это не сработало — молча сдаёмся, лучше не зациклить краш
            }
        }

        private static void SafeAppendLog(string path, string text)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.AppendAllText(path, text);
            }
            catch { /* фоновый режим — окно показать нельзя */ }
        }
    }
}
