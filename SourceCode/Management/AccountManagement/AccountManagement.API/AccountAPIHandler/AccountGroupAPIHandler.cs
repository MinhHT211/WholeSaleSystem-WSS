using AccountManagement.DataAccess.Repositories.UnitOfWork;
using AccountManagement.Domains.EnumModels;
using AccountManagement.Domains.Individual;
using Common.Core.APIResponse;
using Core.EnumModels;
using MassTransitPublisher.Publishers;
using MassTransitPublisher.TransitModels.SyncKeycloak;
using Microsoft.Extensions.Options;
using RedisCache;

namespace AccountManagement.API.AccountAPIHandler
{
    public interface IAccountGroupAPIHandler
    {
        Task<StatusResult<List<AccountGroupInfo>>> GetAllAccountGroups();

        Task<StatusResult<AccountGroupInfo>> AddOrUpdateAccountGroup(AccountGroupInfo accountGroup);

        Task<StatusResult<bool>> RemoveAccountGroup(long accountGroupInfoId);

        Task<StatusResult<AccountGroupInfo?>> GetAccountGroupById(long accountGroupInfoId);
    }

    public class AccountGroupAPIHandler : IAccountGroupAPIHandler
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AccountGroupAPIHandler> _logger;
        private readonly ICurrentContext _currentContext;
        private readonly IBus _bus;
        private readonly AccountServiceConfig _accountServiceConfig;
        private readonly IRedisCacheService _redisCache;


        public AccountGroupAPIHandler(
            ILogger<AccountGroupAPIHandler> logger,
            IServiceScopeFactory scopeFactory,
            ICurrentContext currentContext,
            IBus bus,
            IOptionsSnapshot<AccountServiceConfig> accountServiceConfig,
            IRedisCacheService redisCache)
        {
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
            this._currentContext = currentContext ?? throw new ArgumentNullException(nameof(currentContext));
            this._bus = bus;
            this._accountServiceConfig = accountServiceConfig?.Value ??
                throw new ArgumentNullException(nameof(accountServiceConfig));
            _redisCache = redisCache;
        }

        public async Task<StatusResult<List<AccountGroupInfo>>> GetAllAccountGroups()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                    var data = await uow.AccountGroupRepository.GetAccountGroupInfos();
                    return data;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while getting all account groups");
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<AccountGroupInfo>> AddOrUpdateAccountGroup(AccountGroupInfo accountGroup)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                    var status = await ValidateAccountGroup(uow, accountGroup);

                    if (!status.IsSuccessCode())
                    {
                        return status;
                    }

                    var (result, syncInfo) = await uow.AccountGroupRepository.AddOrUpdateAccountGroup(accountGroup);

                    if (result is null)
                    {
                        return GeneralCode.NotSuccess;
                    }

                    // Publish to RabbitMQ for Keycloak sync
                    await RabbitMQPublisher.SendMessage(
                        new SyncKeycloakInfo
                        {
                            SyncTypeId =
                                syncInfo.IsDeleted
                                        ? EnumSyncKeyCloakType.DeleteAccountGroup
                                        : EnumSyncKeyCloakType.AddOrUpdateAccountGroup,
                            SyncAccountGroupInfo = syncInfo
                        },
                        _logger,
                        _bus,
                        _accountServiceConfig.RabbitMQEndpoints.SyncKeycloakInfo_Endpoint);

                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while AddOrUpdate AccountGroup");
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<bool>> RemoveAccountGroup(long accountGroupInfoId)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                    var (isRemoved, syncInfo) = await uow.AccountGroupRepository.RemoveAccountGroup(accountGroupInfoId);

                    if (!isRemoved || syncInfo is null)
                    {
                        return eAccountGroupErrorCode.AccountGroupNotFound;
                    }

                    await RabbitMQPublisher.SendMessage(
                        new SyncKeycloakInfo
                        {
                            SyncTypeId = EnumSyncKeyCloakType.DeleteAccountGroup,
                            SyncAccountGroupInfo = syncInfo
                        },
                        _logger,
                        _bus,
                        _accountServiceConfig.RabbitMQEndpoints.SyncKeycloakInfo_Endpoint);

                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while Remove AccountGroup {AccountGroupInfoId}", accountGroupInfoId);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        public async Task<StatusResult<AccountGroupInfo?>> GetAccountGroupById(long accountGroupInfoId)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                    var data = await uow.AccountGroupRepository.GetAccountGroupById(accountGroupInfoId);

                    if (data == null)
                    {
                        return eAccountGroupErrorCode.AccountGroupNotFound;
                    }

                    return data;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Get AccountGroupInfo by id {AccountGroupInfoId} failed: {Message}",
                        accountGroupInfoId,
                        ex.Message);
                    return GeneralCode.InternalServerError;
                }
            }
        }

        #region Private method
        private async Task<Enum> ValidateAccountGroup(IAccountManagementUoW uow, AccountGroupInfo accountGroup)
        {
            if (string.IsNullOrWhiteSpace(accountGroup.Code))
            {
                return eAccountGroupErrorCode.AccountGroupCodeRequired;
            }

            if (string.IsNullOrWhiteSpace(accountGroup.Name))
            {
                return eAccountGroupErrorCode.AccountGroupNameRequired;
            }

            var existed = await uow.AccountGroupRepository.GetAccountGroupByCode(accountGroup.Code);

            if (existed != null && existed.AccountGroupInfoId != accountGroup.AccountGroupInfoId)
            {
                return eAccountGroupErrorCode.AccountGroupCodeDuplicated;
            }

            return GeneralCode.Success;
        }
        #endregion
    }
}