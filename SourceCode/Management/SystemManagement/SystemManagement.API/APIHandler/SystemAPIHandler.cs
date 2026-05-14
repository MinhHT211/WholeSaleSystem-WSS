using Common.Core.APIResponse;
using Core.EnumModels;
using RedisCache;
using SystemManagement.DataAccess.Repositories.UnitOfWork;
using SystemManagement.Domains.EnumModels;
using SystemManagement.Domains.Information;
using WSS.Shared;

namespace SystemManagement.API.APIHandler
{
    public interface ISystemAPIHandler
    {
        Task<StatusResult<SystemInfo>> GetSystemInformation(long systemId);
        Task<StatusResult<List<SystemInfo>>> GetAllSystemInfos();
    }

    public class SystemAPIHandler : ISystemAPIHandler
    {
        #region "Properties"
        private readonly ILogger<SystemAPIHandler> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IRedisCacheService _redisCacheService;
        #endregion

        #region "Constructor method"
        public SystemAPIHandler(
            ILogger<SystemAPIHandler> logger,
            IServiceScopeFactory scopeFactory,
            IRedisCacheService redisCacheService)
        {
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
            this._redisCacheService = redisCacheService ?? throw new ArgumentNullException(nameof(redisCacheService));
        }
        #endregion

        public async Task<StatusResult<SystemInfo>> GetSystemInformation(long systemId)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var cacheConfig = RedisCacheKeyStore.SystemInfoByIdKey(systemId);
                    var cachedSystem = await _redisCacheService.GetObjectAsync<SystemInfo>(
                        cacheConfig.Key,
                        async () =>
                        {
                            var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                            return await uow.SystemRepository.GetSystemInfoBySystemId(systemId);
                        },
                        cacheConfig.TimeoutInSeconds);

                    if (cachedSystem is null)
                    {
                        return eSytemErrorCode.SystemNotFound;
                    }

                    return cachedSystem;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Get system info by id {SystemId} failed: {Message}", systemId, ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<List<SystemInfo>>> GetAllSystemInfos()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var cacheConfig = RedisCacheKeyStore.AllSystemInfosKey();
                    var cachedSystems = await _redisCacheService.GetObjectAsync<List<SystemInfo>>(
                        cacheConfig.Key,
                        async () =>
                        {
                            var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                            var systemsDict = await uow.SystemRepository.GetSystemInfos();
                            return systemsDict.Values.ToList();
                        },
                        cacheConfig.TimeoutInSeconds);

                    if (cachedSystems == null || !cachedSystems.Any())
                    {
                        _logger.LogWarning("No system infos found");
                        return new List<SystemInfo>();
                    }

                    _logger.LogDebug("Retrieved {Count} system infos from cache/database", cachedSystems.Count);
                    return cachedSystems;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GetAllSystemInfos failed: {Message}", ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }
    }
}
