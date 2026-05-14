namespace RedisCache.Models
{
    public class CacheKeyConfig
    {
        public string Key { get; set; }
        public int TimeoutInSeconds { get; set; }
    }
}
