namespace AppSetting.Models
{
    public class CacheTimeoutSetting
    {
        public CacheLevel RedisCache { get; set; }
    }
    public class CacheLevel
    {
        public int TimeoutInSeconds { get; set; }
    }
}
