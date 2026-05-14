namespace RedisCache
{
    public class RedisCacheOption<T>
    {
        public Func<T, bool> InvalidDataFunc { get; set; } = _ => false;
        public long? RedisTimeout { get; set; }
        public long? InvalidDataRedisTimeout { get; set; }
        public bool ThrowException { get; set; }
        public bool IsUseProtobuf { get; set; } = false;
    }
}
