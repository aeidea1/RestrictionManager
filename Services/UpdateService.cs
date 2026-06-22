using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace RestrictionManager.Services
{
    public class UpdateInfo
    {
        public bool UpdateAvailable { get; set; }
        public string LatestVersion { get; set; } = "";
        public string CurrentVersion { get; set; } = "";
        public string ReleaseUrl { get; set; } = "";
        public string? Error { get; set; }
    }

    public static class UpdateService
    {
        // Замените на ваш GitHub username/repo после публикации
        private const string RepoOwner = "aeidea1";
        private const string RepoName  = "RestrictionManager";

        public static string CurrentVersion =>
            System.Reflection.Assembly.GetExecutingAssembly()
                  .GetName().Version?.ToString(3) ?? "1.0.0";

        public static async Task<UpdateInfo> CheckAsync()
        {
            var info = new UpdateInfo { CurrentVersion = CurrentVersion };
            try
            {
                using var http = new HttpClient();
                http.Timeout = TimeSpan.FromSeconds(8);
                http.DefaultRequestHeaders.Add("User-Agent", "RestrictionManager");

                var url = $"https://api.github.com/repos/{RepoOwner}/{RepoName}/releases/latest";
                var json = await http.GetStringAsync(url);

                using var doc = JsonDocument.Parse(json);
                var tag = doc.RootElement.GetProperty("tag_name").GetString() ?? "";
                var htmlUrl = doc.RootElement.GetProperty("html_url").GetString() ?? "";

                info.LatestVersion = tag.TrimStart('v');
                info.ReleaseUrl = htmlUrl;

                info.UpdateAvailable = IsNewer(info.LatestVersion, info.CurrentVersion);
            }
            catch (Exception ex)
            {
                info.Error = ex.Message;
            }
            return info;
        }

        private static bool IsNewer(string remote, string local)
        {
            if (!Version.TryParse(remote, out var r)) return false;
            if (!Version.TryParse(local,  out var l)) return false;
            return r > l;
        }
    }
}
