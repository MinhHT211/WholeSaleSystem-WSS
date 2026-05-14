namespace AppSetting.Models
{
    public class KeyCloakSetting
    {
        public string ServerUrl { get; set; }
        public string Audience { get; set; }
        public string RequireHttpsMetadata { get; set; }
        public string AdminUsername { get; set; }
        public string AdminPassword { get; set; }
    }
}
