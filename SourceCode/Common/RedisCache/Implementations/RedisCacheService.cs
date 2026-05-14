namespace RedisCache.Implementations
{
    public class RedisCacheService : IRedisCacheService
    {
        static readonly int RedisDbNumber = 0;

        readonly AppConfig _appConfig;
        readonly ILogger<RedisCacheService> _logger;
        static long? _cacheTimeoutTicks;

        static bool RedisFail = false;
        static DateTime RedisFailDateTime = DateTime.Now;
        static int RetryRedisInMinute = 5;
        private readonly IDatabase redisCache;


        public RedisCacheService(IOptions<AppConfig> appConfig, ILogger<RedisCacheService> logger)
        {
            _appConfig = appConfig.Value;
            _logger = logger;
            var name = eRedisCacheConnectionName.Default;
            RedisCacheFactory.AppConfig = appConfig.Value;
            redisCache = RedisCacheFactory.GetDataBase(RedisDbNumber, name);
        }

        public T GetObjectWithoutSet<T>(string key) where T : class
        {
            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return null;
            }

            var cacheState = TryToGet(key, out T item, isUseProtobuf: false);
            if (cacheState == eCacheState.OK)
            {
                return item;
            }

            return null;
        }

        public string GetStringWithoutSet(string key, int redisDb)
        {
            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return null;
            }
            string value = null;
            var cacheState = TryToGet(key, out value, redisDb);
            if (cacheState == eCacheState.OK)
            {
                return value;
            }

            return null;
        }

        public string GetStringWithoutSet(string key)
        {
            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return null;
            }
            string value = null;
            var cacheState = TryToGet(key, out value);
            if (cacheState == eCacheState.OK)
            {
                return value;
            }

            return null;
        }

        public T GetObject<T>(string key, Func<T> func, long? timeoutInSeconds = null) where T : class
        { return GetObject(key, func, new RedisCacheOption<T>() { RedisTimeout = timeoutInSeconds }); }

        public T GetObject<T>(string key, Func<T> func, RedisCacheOption<T> option = null) where T : class
        {
            var t = GetSetObjectAsync<T>(
                key,
                () =>
                {
                    return Task.Factory.StartNew(func);
                },
                option);
            t.Wait();
            return t.Result;
        }

        public Task<T> GetObjectAsync<T>(
            string key,
            Func<Task<T>> func,
            long? timeoutInSeconds = null,
            bool throwException = false)
            where T : class
        {
            return GetSetObjectAsync<T>(
                key,
                func,
                new RedisCacheOption<T>() { RedisTimeout = timeoutInSeconds, ThrowException = throwException });
        }

        public async Task<T> GetSetObjectAsync<T>(string key, Func<Task<T>> func, RedisCacheOption<T> option = null)
            where T : class
        {
            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return await func();
            }

            var cacheState = TryToGet(key, out T item, isUseProtobuf: option?.IsUseProtobuf);
            if (cacheState == eCacheState.OK)
            {
                return item;
            }

            if (cacheState == eCacheState.Exception)
            {
                RedisFail = true;
                RedisFailDateTime = DateTime.Now;
                return await func();
            }

            try
            {
                var freshObj = await func();

                var timeoutInSeconds = option?.RedisTimeout;

                if (option?.InvalidDataFunc != null && option.InvalidDataFunc(freshObj))
                {
                    timeoutInSeconds = option?.RedisTimeout;
                }

                Set(key, freshObj, timeoutInSeconds, isUseProtobuf: option?.IsUseProtobuf);

                return freshObj;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetObjectAsync key: {key}");
                if (option.ThrowException)
                {
                    throw;
                }
                return null;
            }
        }

        public bool KeyExists(string key)
        {
            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return false;
            }

            var cacheState = TryKeyExists(key);
            if (cacheState == eCacheState.OK)
            {
                return true;
            }

            if (cacheState == eCacheState.Exception)
            {
                RedisFail = true;
                RedisFailDateTime = DateTime.Now;
            }
            return false;
        }

        public async Task<T> UpdateObjectAsync<T>(string key, Func<Task<T>> func, long? timeoutInSeconds = null)
            where T : class
        {
            try
            {
                var freshObj = await func();
                Set(key, freshObj, timeoutInSeconds);
                return freshObj;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"UpdateObjectAsync key: {key}");
                return null;
            }
        }

        public bool SetObject(string key, object obj, long? timeoutInSeconds = null)
        {
            try
            {
                Set(key, obj, timeoutInSeconds);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"SetObject key: {key}");
                return false;
            }
        }

        public async Task<bool> SetExpired(string key, long timeoutInSeconds)
        {
            try
            {
                if (await redisCache.KeyExpireAsync(key, TimeSpan.FromSeconds(timeoutInSeconds)))
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"SetExpired key: {key}");
                return false;
            }
        }

        public async Task<bool> SetExpired(string key, TimeSpan expiry)
        {
            try
            {
                if (await redisCache.KeyExpireAsync(key, expiry))
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"SetExpired key: {key}");
                return false;
            }
        }

        public async Task<bool> Clear(string key)
        {
            try
            {
                if (await redisCache.KeyDeleteAsync(key))
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Clear key: {key}");
                return false;
            }
        }

        #region Cache_Hash
        public bool SetHashCahe<T>(string hashKey, IDictionary<string, T> keyValues, long? timeoutInSeconds = null)
        {
            try
            {
                var existKeyHash = KeyExists(hashKey);
                List<HashEntry> hashEntries = new List<HashEntry>();
                foreach (var keyValue in keyValues)
                {
                    hashEntries.Add(new HashEntry(keyValue.Key, JsonConvert.SerializeObject(keyValue.Value)));
                }
                if (!existKeyHash)
                {
                    SetHash(hashKey, hashEntries.ToArray(), timeoutInSeconds);
                }
                else
                {
                    SetFieldForHash(hashKey, hashEntries.ToArray());
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"SetFieldHashCahe hashKey {hashKey}");
                return false;
            }
        }

        public T GetHashObjectAsync<T>(string hashkey, string keyField, long? timeoutInSeconds = null)
        {
            var (cacheState, item) = TryToGet<T>(hashkey, keyField);
            if (cacheState == eCacheState.OK)
            {
                return item;
            }

            return default(T);
        }

        public Dictionary<string, T> GetAllKeyHash<T>(string hashKey)
        {
            var result = new Dictionary<string, T>();
            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return result;
            }
            try
            {
                result = redisCache.HashGetAll(hashKey)
                    .ToDictionary(x => x.Name.ToString(), x => JsonConvert.DeserializeObject<T>(x.Value));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetAllKeyHash key: {hashKey}");
            }
            return result;
        }

        public bool ExistsHashFiedKey(string hashKey, string keyField)
        {
            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return false;
            }

            var cacheState = TryKeyExistsAsync(hashKey, keyField);
            if (cacheState == eCacheState.OK)
            {
                return true;
            }

            if (cacheState == eCacheState.Exception)
            {
                RedisFail = true;
                RedisFailDateTime = DateTime.Now;
            }
            return false;
        }
        #endregion

        private void SetHash(string keyHash, HashEntry[] hashEntries, long? timeoutInSeconds = null)
        {
            var cacheTimeoutTicks = timeoutInSeconds != null
                ? TimeSpan.FromSeconds(timeoutInSeconds.Value).Ticks
                : (DateTime.Now.AddDays(2) - DateTime.Now).Ticks;

            redisCache.HashSet(keyHash, hashEntries);
            redisCache.KeyExpire(keyHash, TimeSpan.FromTicks(cacheTimeoutTicks));
        }

        private void SetFieldForHash(string keyHash, HashEntry[] hashEntries)
        { redisCache.HashSet(keyHash, hashEntries); }

        private void Set<T>(string key, T value, long? timeoutInSeconds = null, bool? isUseProtobuf = false)
        {
            try
            {
                var cacheTimeoutTicks = timeoutInSeconds != null
                    ? TimeSpan.FromSeconds(timeoutInSeconds.Value).Ticks
                    : _cacheTimeoutTicks ??
                        ((long)(_cacheTimeoutTicks =
                            TimeSpan.FromSeconds(_appConfig?.TimeoutCache?.RedisCache?.TimeoutInSeconds ?? 1800).Ticks));


                if (isUseProtobuf == true)
                {
                    var dataInBytes = ProtobufSerializer.Serialize(value);
                    redisCache.StringSet(key, dataInBytes, TimeSpan.FromTicks(cacheTimeoutTicks));
                }
                else
                {
                    redisCache.StringSet(key, JsonConvert.SerializeObject(value), TimeSpan.FromTicks(cacheTimeoutTicks));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RedisCache Error Set key: {key}");
            }
        }

        private eCacheState TryToGet<T>(string key, out T result, bool? isUseProtobuf) where T : class
        {
            result = null;
            try
            {
                eCacheState state = eCacheState.Null;

                if (isUseProtobuf == true)
                {
                    state = TryToGetRedisValue(key, out var redisValue);
                    if (state == eCacheState.OK)
                    {
                        result = ProtobufSerializer.Deserialize<T>(redisValue);
                    }
                }
                else
                {
                    state = TryToGet(key, out string value);
                    if (state == eCacheState.OK)
                    {
                        result = JsonConvert.DeserializeObject<T>(value);
                    }
                }

                return state;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RedisCache Error TryToGet key: {key}");
                return eCacheState.Exception;
            }
        }

        private eCacheState TryToGet(string key, out string result, int redisDbNumber)
        {
            result = null;
            try
            {
                var value = redisCache.StringGet(key);

                if (!value.IsNullOrEmpty)
                {
                    result = value;
                    return eCacheState.OK;
                }
                else
                {
                    return eCacheState.Null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"TryToGet key: {key}");
                return eCacheState.Exception;
            }
        }

        private eCacheState TryToGet(string key, out string result)
        {
            result = null;
            try
            {
                var value = redisCache.StringGet(key);

                if (!value.IsNullOrEmpty)
                {
                    result = value;
                    return eCacheState.OK;
                }
                else
                {
                    return eCacheState.Null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"TryToGet key: {key}");
                return eCacheState.Exception;
            }
        }

        private eCacheState TryToGetRedisValue(string key, out RedisValue result)
        {
            result = RedisValue.Null;
            try
            {
                var value = redisCache.StringGet(key);

                if (!value.IsNullOrEmpty)
                {
                    result = value;
                    return eCacheState.OK;
                }
                else
                {
                    return eCacheState.Null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"TryToGetRedisValue key: {key}");
                return eCacheState.Exception;
            }
        }

        private async Task<(eCacheState, string)> TryToGet(string keyHash, string keyField)
        {
            var result = string.Empty;
            try
            {
                var value = await redisCache.HashGetAsync(keyHash, keyField);

                if (!value.IsNullOrEmpty)
                {
                    result = value;
                    return (eCacheState.OK, result);
                }
                else
                {
                    return (eCacheState.Null, result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"TryToGet key: {keyHash}");
                return (eCacheState.Exception, result);
                ;
            }
        }

        private (eCacheState, T) TryToGet<T>(string keyHash, string keyField)
        {
            try
            {
                var value = redisCache.HashGet(keyHash, keyField);

                if (!value.IsNullOrEmpty)
                {
                    var result = JsonConvert.DeserializeObject<T>(value);
                    return (eCacheState.OK, result);
                }
                else
                {
                    return (eCacheState.Null, default(T));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"TryToGet key: {keyHash}");
                return (eCacheState.Exception, default(T));
                ;
            }
        }

        private eCacheState TryKeyExists(string key)
        {
            try
            {
                var value = redisCache.KeyExists(key);

                if (value)
                {
                    return eCacheState.OK;
                }
                else
                {
                    return eCacheState.Null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"TryKeyExisted key: {key}");
                return eCacheState.Exception;
            }
        }

        private eCacheState TryKeyExistsAsync(string hashkey, string keyField)
        {
            try
            {
                var value = redisCache.HashExists(hashkey, keyField);

                if (value)
                {
                    return eCacheState.OK;
                }
                else
                {
                    return eCacheState.Null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"TryKeyExisted key: {hashkey}");
                return eCacheState.Exception;
            }
        }

        #region List Cache
        public async Task<bool> SetListAsync<T>(string key, IEnumerable<T> items, long? timeoutInSeconds = null)
        {
            try
            {
                if (items == null)
                {
                    return false;
                }

                // Delete existing list
                await redisCache.KeyDeleteAsync(key);

                // Add all items to list
                var values = items.Select(item => (RedisValue)JsonConvert.SerializeObject(item)).ToArray();

                if (values.Length > 0)
                {
                    await redisCache.ListRightPushAsync(key, values);

                    // Set expiration
                    var cacheTimeoutTicks = timeoutInSeconds != null
                        ? TimeSpan.FromSeconds(timeoutInSeconds.Value).Ticks
                        : _cacheTimeoutTicks ??
                            ((long)(_cacheTimeoutTicks =
                                TimeSpan.FromSeconds(_appConfig?.TimeoutCache?.RedisCache?.TimeoutInSeconds ?? 1800)
                                    .Ticks));

                    await redisCache.KeyExpireAsync(key, TimeSpan.FromTicks(cacheTimeoutTicks));
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"SetListAsync key: {key}");
                return false;
            }
        }

        public async Task<List<T>> GetAllListAsync<T>(string key)
        {
            var result = new List<T>();

            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return result;
            }

            try
            {
                var values = await redisCache.ListRangeAsync(key, 0, -1);

                foreach (var value in values)
                {
                    if (!value.IsNullOrEmpty)
                    {
                        result.Add(JsonConvert.DeserializeObject<T>(value));
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetAllListAsync key: {key}");
                return result;
            }
        }

        public async Task<List<T>> GetListPageAsync<T>(string key, int pageIndex, int pageSize)
        {
            var result = new List<T>();

            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return result;
            }

            try
            {
                var start = pageIndex * pageSize;
                var stop = start + pageSize - 1;

                var values = await redisCache.ListRangeAsync(key, start, stop);

                foreach (var value in values)
                {
                    if (!value.IsNullOrEmpty)
                    {
                        result.Add(JsonConvert.DeserializeObject<T>(value));
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetListPageAsync key: {key}, pageIndex: {pageIndex}, pageSize: {pageSize}");
                return result;
            }
        }

        public async Task<long> GetListCountAsync(string key)
        {
            if (RedisFail && DateTime.Now.Subtract(RedisFailDateTime).Minutes < RetryRedisInMinute)
            {
                return 0;
            }

            try
            {
                return await redisCache.ListLengthAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetListCountAsync key: {key}");
                return 0;
            }
        }

        public async Task<long> AddToListAsync<T>(string key, T item, long? timeoutInSeconds = null)
        {
            try
            {
                var serialized = JsonConvert.SerializeObject(item);
                var result = await redisCache.ListRightPushAsync(key, serialized);

                // Update expiration if specified
                if (timeoutInSeconds.HasValue)
                {
                    await redisCache.KeyExpireAsync(key, TimeSpan.FromSeconds(timeoutInSeconds.Value));
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"AddToListAsync key: {key}");
                return 0;
            }
        }

        public async Task<long> AddRangeToListAsync<T>(string key, IEnumerable<T> items, long? timeoutInSeconds = null)
        {
            try
            {
                if (items == null || !items.Any())
                {
                    return 0;
                }

                var values = items.Select(item => (RedisValue)JsonConvert.SerializeObject(item)).ToArray();
                var result = await redisCache.ListRightPushAsync(key, values);

                // Update expiration if specified
                if (timeoutInSeconds.HasValue)
                {
                    await redisCache.KeyExpireAsync(key, TimeSpan.FromSeconds(timeoutInSeconds.Value));
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"AddRangeToListAsync key: {key}");
                return 0;
            }
        }

        public async Task<long> RemoveFromListAsync<T>(string key, T item)
        {
            try
            {
                var serialized = JsonConvert.SerializeObject(item);
                return await redisCache.ListRemoveAsync(key, serialized);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RemoveFromListAsync key: {key}");
                return 0;
            }
        }

        public async Task<bool> ClearListAsync(string key)
        {
            try
            {
                return await redisCache.KeyDeleteAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ClearListAsync key: {key}");
                return false;
            }
        }
        #endregion
    }
}
