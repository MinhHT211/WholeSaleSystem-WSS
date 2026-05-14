namespace RedisCache
{
    public interface IRedisCacheService
    {
        T GetObjectWithoutSet<T>(string key) where T : class;

        string GetStringWithoutSet(string key);
        string GetStringWithoutSet(string key, int redisDb);

        /// <summary>
        /// 1. This function will handle exception in func, a NULL value will be returned in this case
        /// 2. If func is return NULL, then NULL value will be stored into cache
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        T GetObject<T>(string key, Func<T> func, long? timeoutInSeconds = null) where T : class;

        T GetObject<T>(string key, Func<T> func, RedisCacheOption<T> option = null) where T : class;
        bool KeyExists(string key);
        Task<T> GetObjectAsync<T>(string key, Func<Task<T>> func, long? timeoutInSeconds = null, bool throwException = false) where T : class;
        Task<T> GetSetObjectAsync<T>(string key, Func<Task<T>> func, RedisCacheOption<T> option = null) where T : class;
        Task<T> UpdateObjectAsync<T>(string key, Func<Task<T>> func, long? timeoutInSeconds = null) where T : class;
        bool SetObject(string key, object obj, long? timeoutInSeconds = null);
        Task<bool> SetExpired(string key, long timeoutInSeconds);
        Task<bool> SetExpired(string key, TimeSpan expiry);
        Task<bool> Clear(string key);

        #region Hash Cache
        bool ExistsHashFiedKey(string hashkey, string keyField);
        bool SetHashCahe<T>(string hashKey, IDictionary<string, T> keyValues, long? timeoutInSeconds = null);

        T GetHashObjectAsync<T>(string hashkey, string keyField, long? timeoutInSeconds = null);
        Dictionary<string, T> GetAllKeyHash<T>(string hashKey);
        #endregion

        #region List Cache
        /// <summary>
        /// Set entire list to Redis (replace existing list if any)
        /// </summary>
        Task<bool> SetListAsync<T>(string key, IEnumerable<T> items, long? timeoutInSeconds = null);

        /// <summary>
        /// Get all items from Redis list
        /// </summary>
        Task<List<T>> GetAllListAsync<T>(string key);

        /// <summary>
        /// Get paginated items from Redis list
        /// </summary>
        /// <param name="key">Redis key</param>
        /// <param name="pageIndex">Page index (0-based)</param>
        /// <param name="pageSize">Number of items per page</param>
        Task<List<T>> GetListPageAsync<T>(string key, int pageIndex, int pageSize);

        /// <summary>
        /// Get total count of items in Redis list
        /// </summary>
        Task<long> GetListCountAsync(string key);

        /// <summary>
        /// Add single item to the end of Redis list
        /// </summary>
        Task<long> AddToListAsync<T>(string key, T item, long? timeoutInSeconds = null);

        /// <summary>
        /// Add multiple items to the end of Redis list
        /// </summary>
        Task<long> AddRangeToListAsync<T>(string key, IEnumerable<T> items, long? timeoutInSeconds = null);

        /// <summary>
        /// Remove item from Redis list by value
        /// </summary>
        Task<long> RemoveFromListAsync<T>(string key, T item);

        /// <summary>
        /// Clear all items from Redis list
        /// </summary>
        Task<bool> ClearListAsync(string key);
        #endregion
    }
}
