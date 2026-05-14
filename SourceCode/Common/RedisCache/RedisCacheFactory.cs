using AppSetting;
using AppSetting.Models;
using RedisCache.Enums;
using RedLockNet.SERedis.Configuration;
using StackExchange.Redis;
using System.Net;

namespace RedisCache
{
    public static class RedisCacheFactory
    {
        static readonly Dictionary<eRedisCacheConnectionName, object> _connectionsLock = Enum.GetValues(typeof(eRedisCacheConnectionName)).Cast<eRedisCacheConnectionName>().ToDictionary(i => i, i => new object());
        static readonly Dictionary<eRedisCacheConnectionName, ConnectionMultiplexer> _connections = Enum.GetValues(typeof(eRedisCacheConnectionName)).Cast<eRedisCacheConnectionName>().ToDictionary(i => i, i => (ConnectionMultiplexer)null);
        static ConfigurationOptions _default_configOptions = null;
        static object _configOptions_lock = new object();


        private static AppConfig _appConfig;
        public static AppConfig AppConfig
        {
            get { return _appConfig; }
            set { _appConfig = value; }
        }


        public static ConfigurationOptions GetConfigurationOptions(eRedisCacheConnectionName name)
        {
            lock (_configOptions_lock)
            {
                switch (name)
                {
                    default:
                        if (_default_configOptions == null)
                        {
                            _default_configOptions = _GetOption(AppConfig.Redis);
                        }
                        return _default_configOptions;
                }
            }
        }

        private static ConfigurationOptions _GetOption(RedisSetting redisSetting)
        {
            var options = new ConfigurationOptions();
            var addedEndpoints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            void AddUniqueEndpoint(string host, int? port)
            {
                if (string.IsNullOrWhiteSpace(host))
                {
                    return;
                }

                var endpointHost = host.Trim();
                var endpointPort = port ?? 6379;
                var endpointKey = $"{endpointHost}:{endpointPort}";

                if (addedEndpoints.Add(endpointKey))
                {
                    options.EndPoints.Add(endpointHost, endpointPort);
                }
            }

            if (redisSetting?.Endpoints != null && redisSetting?.Endpoints.Count > 0)
            {
                foreach (var item in redisSetting.Endpoints)
                {
                    AddUniqueEndpoint(item?.Host, item?.Port);
                }
            }
            else
            {
                AddUniqueEndpoint(redisSetting?.Host, redisSetting?.Port);
            }

            if (!string.IsNullOrEmpty(redisSetting.Password))
            {
                options.Password = redisSetting.Password;
            }
            options.Ssl = redisSetting.Ssl;

            options.AbortOnConnectFail = false;
            options.ConnectTimeout = 10 * 1000;
            options.SyncTimeout = 10 * 1000;
            options.KeepAlive = 180;
            return options;
        }

        private static List<RedLockEndPoint> _redlockEndpoint = null;
        public static List<RedLockEndPoint> GetRedLockEndpoints()
        {
            if (_redlockEndpoint == null)
            {
                var appConfig = AppConfig;

                var endpoint = new RedLockEndPoint();
                if (appConfig.Redis.Endpoints != null && appConfig.Redis.Endpoints.Count > 0)
                {
                    foreach (var item in appConfig.Redis.Endpoints)
                    {
                        endpoint.EndPoints.Add(new DnsEndPoint(item.Host, item.Port ?? 6379));
                    }
                }
                else
                {
                    endpoint.EndPoints.Add(new DnsEndPoint(appConfig?.Redis?.Host ?? "127.0.0.1", appConfig.Redis.Port ?? 6379));
                }
                if (!string.IsNullOrEmpty(appConfig.Redis.Password))
                {
                    endpoint.Password = appConfig.Redis.Password;
                }
                endpoint.Ssl = appConfig.Redis.Ssl;
                //endpoint.AbortOnConnectFail = true;
                endpoint.ConnectionTimeout = 15 * 1000;
                //endpoint.KeepAlive = 180;
                _redlockEndpoint = new List<RedLockEndPoint> { endpoint };
            }
            return _redlockEndpoint;
        }
        private static Dictionary<string, string> _redlockEndpointInfo = new Dictionary<string, string>();
        public static Dictionary<string, string> GetRedLockEndpointsInfo()
        {
            if (_redlockEndpointInfo == null || _redlockEndpointInfo.Count == 0)
            {
                var endpoints = GetRedLockEndpoints();
                _redlockEndpointInfo = new Dictionary<string, string>
                {
                    {"hosts", string.Join(",", endpoints.Select(e => $"{EndPointCollection.ToString(e.EndPoint)}")) }
                };
            }
            return _redlockEndpointInfo;
        }

        public static void InitRedisCacheFactory()
        {
            var warmupEndPoints = GetConfigurationOptions(eRedisCacheConnectionName.Default);
            ThreadPool.SetMinThreads(10, 10);
        }

        public static ConnectionMultiplexer GetConnectionMultiplexer(eRedisCacheConnectionName name = eRedisCacheConnectionName.Default)
        {
            lock (_connectionsLock[name])
            {
                var connection = _connections[name];
                if (connection == null || !connection.IsConnected)
                {
                    if (connection != null)
                    {
                        connection.Dispose();
                    }
                    connection = _GetNewConnection(name);
                    _connections[name] = connection;
                }
                return connection;
            }
        }

        private static ConnectionMultiplexer _GetNewConnection(eRedisCacheConnectionName name)
        {
            var options = GetConfigurationOptions(name);
            return ConnectionMultiplexer.Connect(options);
        }
        public static IDatabase GetDataBase(int db, eRedisCacheConnectionName name)
        {
            return GetConnectionMultiplexer(name).GetDatabase(db);
        }

        public static IServer GetServer(eRedisCacheConnectionName name = eRedisCacheConnectionName.Default)
        {
            var connection = GetConnectionMultiplexer(name);
            return connection.GetServer(connection.GetEndPoints()[0]);
        }
    }
}
