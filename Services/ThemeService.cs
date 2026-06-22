using System;
using System.Windows;

namespace RestrictionManager.Services
{
    public enum AppTheme { Light, Dark }

    public static class ThemeService
    {
        public static AppTheme Current { get; private set; } = AppTheme.Light;

        public static void Apply(AppTheme theme)
        {
            Current = theme;
            var dict = Application.Current.Resources.MergedDictionaries;

            // Удаляем предыдущую тему
            for (int i = dict.Count - 1; i >= 0; i--)
            {
                var src = dict[i].Source?.ToString() ?? "";
                if (src.Contains("Light.xaml") || src.Contains("Dark.xaml"))
                    dict.RemoveAt(i);
            }

            var uri = theme == AppTheme.Dark
                ? new Uri("Themes/Dark.xaml", UriKind.Relative)
                : new Uri("Themes/Light.xaml", UriKind.Relative);

            dict.Add(new ResourceDictionary { Source = uri });
        }

        public static void Toggle() =>
            Apply(Current == AppTheme.Light ? AppTheme.Dark : AppTheme.Light);
    }
}
