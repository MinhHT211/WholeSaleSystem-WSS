namespace AppSetting
{
    public partial class AppConfig
    {
        public RedisSetting Redis { get; set; }
        public KeyCloakSetting KeyCloak { get; set; }
        public string KeycloakDefaultRealm { get; set; }
        public ServiceUrlsSetting ServiceUrls { get; set; }
    }
}
