namespace RedisCache.Models
{
    internal class CacheItem
    {
        public long ExpiredTick { get; set; }
        public Object Obj { get; set; }
    }

    internal enum eCacheState
    {
        Null = 0,
        OK = 1,
        Expired = 2,
        Exception = 3
    }
}
