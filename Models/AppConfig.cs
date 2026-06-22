using System.Collections.Generic;

namespace RestrictionManager.Models
{
    public class UserConfig
    {
        public string UserName { get; set; } = "";
        public List<string> EnabledRestrictionIds { get; set; } = new();
    }

    public class AppConfig
    {
        public List<UserConfig> Users { get; set; } = new();
    }
}
