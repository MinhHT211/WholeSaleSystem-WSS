using System;
using System.Collections.Generic;
using System.Text;

namespace WSS.Shared
{
    public static class RedisCacheKeyStore
    {
        private static string EnvironmentPrefix => Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        private static string Prefix => $"{EnvironmentPrefix}:{AppSettingConstants.SystemName}";

        #region System Infos
        public static CacheKeyConfig AllSystemInfosKey() => new CacheKeyConfig
        {
            Key = $"{Prefix}:SystemInfos:All",
            TimeoutInSeconds = 60 * 60
        };

        public static CacheKeyConfig SystemInfoByIdKey(long systemId) => new CacheKeyConfig
        {
            Key = $"{Prefix}:SystemInfos:{systemId}",
            TimeoutInSeconds = 60 * 60
        };
        #endregion
    }
}
