namespace AppSetting.Models
{
    public class RedisSetting
    {
        [Obsolete]
        public string Host { get; set; }
        public int? Port { get; set; }
        public string Password { get; set; }

        public bool Ssl { get; set; }
        public IList<RedisEndpoint> Endpoints { get; set; }

        public string GetRedisConnectionString()
        {
            var host = Endpoints[0].Host;
            var port = Endpoints[0].Port;
            var password = Password;
            var ssl = Ssl;
            var defaultDatabase = 0;

            return $"{host}:{port},password={password},ssl={ssl},defaultDatabase={defaultDatabase}";
        }
    }

    public class RedisEndpoint
    {
        public string Host { get; set; }
        public int? Port { get; set; }
    }
}
