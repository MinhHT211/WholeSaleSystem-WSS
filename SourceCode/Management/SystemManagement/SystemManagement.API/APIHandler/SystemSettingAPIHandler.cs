using Common.Core.APIResponse;
using Core.EnumModels;
using Core.Extensions;
using SystemManagement.DataAccess.Repositories.UnitOfWork;
using SystemManagement.Domains.EnumModels;
using SystemManagement.Domains.Information;

namespace SystemManagement.API.APIHandler
{
    public interface ISystemSettingAPIHandler
    {
        Task<StatusResult<List<SystemSetting>>> GetAllSystemSettings();

        Task<StatusResult<SystemSetting>> GetSystemSettingByKey(eSystemConfigKey key);

        Task<StatusResult<SystemSetting>> UpdateSystemSetting(SystemSetting input);
    }

    public class SystemSettingAPIHandler : ISystemSettingAPIHandler
    {
        #region "Properties"
        private readonly ILogger<SystemSettingAPIHandler> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        #endregion

        #region "Constructor method"
        public SystemSettingAPIHandler(
            ILogger<SystemSettingAPIHandler> logger,
            IServiceScopeFactory scopeFactory)
        {
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        }
        #endregion

        public async Task<StatusResult<List<SystemSetting>>> GetAllSystemSettings()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                    var result = await uow.SystemSettingRepository.GetAllSystemSettings();
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GetAllSystemSettings failed: {Message}", ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<SystemSetting>> GetSystemSettingByKey(eSystemConfigKey key)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                    var result = await uow.SystemSettingRepository.GetSystemSettingByKey(key);

                    if (result == null)
                        return GeneralCode.InternalServerError;

                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GetSystemSettingByKey {Key} failed: {Message}", key, ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<SystemSetting>> UpdateSystemSetting(SystemSetting input)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<ISystemManagementUoW>();
                    var status = await ValidateSystemSetting(uow, input);
                    if (!status.IsSuccessCode())
                    {
                        return status;
                    }
                    var result = await uow.SystemSettingRepository.UpdateSystemSetting(input);
                    return result;
                }
                catch (KeyNotFoundException ex)
                {
                    _logger.LogWarning(ex, "UpdateSystemSetting not found: {Message}", ex.Message);
                    return GeneralCode.NotSuccess;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "UpdateSystemSetting failed: {Message}", ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        #region Private method
        private async Task<Enum> ValidateSystemSetting(ISystemManagementUoW uow, SystemSetting input)
        {
            if (string.IsNullOrWhiteSpace(input.ConfigGroup))
            {
                return eSytemErrorCode.ConfigGroupRequired;
            }


            if (string.IsNullOrWhiteSpace(input.ConfigKey))
            {
                return eSytemErrorCode.ConfigKeyRequired;
            }

            if (string.IsNullOrWhiteSpace(input.ConfigValue))
            {
                return eSytemErrorCode.ConfigValueRequired;
            }

            return GeneralCode.Success;
        }
        #endregion
    }
}