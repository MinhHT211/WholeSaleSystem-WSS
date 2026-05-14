using Common.Core.APIResponse;
using Core.EnumModels;
using SystemManagement.DataAccess.Repositories.UnitOfWork;
using SystemManagement.Domains.Information;

namespace SystemManagement.API.APIHandler
{
    public interface IVersionInfoAPIHandler
    {
        Task<StatusResult<List<VersionInfo>>> GetAllVersionInfos();

        Task<StatusResult<VersionInfo?>> GetVersionInfoById(long versionInfoId);

        Task<StatusResult<VersionInfo>> AddVersionInfo(VersionInfo input);

        Task<StatusResult<VersionInfo>> UpdateVersionInfo(VersionInfo input);
    }

    public class VersionInfoAPIHandler : IVersionInfoAPIHandler
    {
        private readonly ILogger<VersionInfoAPIHandler> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public VersionInfoAPIHandler(ILogger<VersionInfoAPIHandler> logger, IServiceScopeFactory scopeFactory)
        {
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        }

        public async Task<StatusResult<List<VersionInfo>>> GetAllVersionInfos()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                    var result = await uow.VersionInfoRepository.GetAllVersionInfos();
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GetAllVersionInfos failed: {Message}", ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<VersionInfo?>> GetVersionInfoById(long versionInfoId)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                    var result = await uow.VersionInfoRepository.GetVersionInfoById(versionInfoId);

                    if (result == null)
                        return GeneralCode.NotSuccess;

                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GetVersionInfoById {Id} failed: {Message}", versionInfoId, ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<VersionInfo>> AddVersionInfo(VersionInfo input)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                    var result = await uow.VersionInfoRepository.AddVersionInfo(input);

                    if (result is null)
                        return GeneralCode.NotSuccess;

                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "AddVersionInfo failed: {Message}", ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<VersionInfo>> UpdateVersionInfo(VersionInfo input)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                    var result = await uow.VersionInfoRepository.UpdateVersionInfo(input);

                    if (result is null)
                        return GeneralCode.NotSuccess;

                    return result;
                }
                catch (KeyNotFoundException ex)
                {
                    _logger.LogWarning(ex, "UpdateVersionInfo not found: {Message}", ex.Message);
                    return GeneralCode.NotSuccess;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "UpdateVersionInfo failed: {Message}", ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }
    }
}