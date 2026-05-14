using AccountManagement.DataAccess.Repositories.UnitOfWork;
using AccountManagement.Domains.Privilege.Function;
using AccountManagement.Domains.Privilege.Role;
using Common.Core.APIResponse;
using Core.EnumModels;
using RedisCache;

namespace AccountManagement.API.AccountAPIHandler
{
    public interface IPrivilegeAPIHandler
    {
        Task<StatusResult<List<SystemGroupFunction>>> GetFunctionsForAccount(long accountId);

        Task<StatusResult<List<SystemGroupFunction>>> GetFunctionsForSystem(long systemId);
    }

    public class PrivilegeAPIHandler : IPrivilegeAPIHandler
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PrivilegeAPIHandler> _logger;
        private readonly IRedisCacheService _redisCache;


        public PrivilegeAPIHandler(
            ILogger<PrivilegeAPIHandler> logger, 
            IServiceScopeFactory scopeFactory,
            IRedisCacheService redisCache)
        {
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
            _redisCache = redisCache;
        }

        public async Task<StatusResult<List<SystemGroupFunction>>> GetFunctionsForAccount(long accountId)
        {
            try
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                    List<AccountGroupSystemRole>? systemRoles = await unitOfWork.PrivilegeRepository
                        .GetAccountGroupSystemRolesByAccountId(accountId);

                    if (systemRoles == null)
                    {
                        return GeneralCode.NotSuccess;
                    }

                    List<SystemGroupFunction>? systemGroupFunctions = await unitOfWork.PrivilegeRepository
                        .GetSystemGroupFunctions(systemRoles);

                    if (systemGroupFunctions == null)
                    {
                        return GeneralCode.NotSuccess;
                    }

                    return systemGroupFunctions;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while GetFunctionsForAccount");
                return GeneralCode.InternalServerError;
            }
        }

        public async Task<StatusResult<List<SystemGroupFunction>>> GetFunctionsForSystem(long systemId)
        {
            try
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();


                    List<AccountGroupSystemRole>? systemRoles = await unitOfWork.PrivilegeRepository
                        .GetSystemRolesBySystemId(systemId);

                    if (systemRoles == null)
                    {
                        return GeneralCode.NotSuccess;
                    }

                    List<SystemGroupFunction>? systemGroupFunctions = await unitOfWork.PrivilegeRepository
                        .GetSystemGroupFunctions(systemRoles);

                    if (systemGroupFunctions == null)
                    {
                        return GeneralCode.NotSuccess;
                    }

                    return systemGroupFunctions;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while GetFunctionsForSystem");
                return GeneralCode.InternalServerError;
            }
        }
    }
}
