using Microsoft.Win32;

namespace RestrictionManager.Services
{
    public static class RegistryHelpers
    {
        public static void SetDword(RegistryKey root, string subKeyPath, string valueName, int value)
        {
            using var key = root.CreateSubKey(subKeyPath, true);
            key.SetValue(valueName, value, RegistryValueKind.DWord);
        }

        public static void SetString(RegistryKey root, string subKeyPath, string valueName, string value)
        {
            using var key = root.CreateSubKey(subKeyPath, true);
            key.SetValue(valueName, value, RegistryValueKind.String);
        }

        public static void DeleteValue(RegistryKey root, string subKeyPath, string valueName)
        {
            using var key = root.OpenSubKey(subKeyPath, true);
            key?.DeleteValue(valueName, false);
        }

        public static int? GetDword(RegistryKey root, string subKeyPath, string valueName)
        {
            using var key = root.OpenSubKey(subKeyPath, false);
            var v = key?.GetValue(valueName);
            return v is int i ? i : (int?)null;
        }

        public static string? GetString(RegistryKey root, string subKeyPath, string valueName)
        {
            using var key = root.OpenSubKey(subKeyPath, false);
            return key?.GetValue(valueName) as string;
        }
    }
}
