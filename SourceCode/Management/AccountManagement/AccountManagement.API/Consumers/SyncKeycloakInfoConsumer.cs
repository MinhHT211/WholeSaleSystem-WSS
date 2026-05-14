using AccountManagement.API.Services.Keycloak;
using AccountManagement.DataAccess.Repositories.UnitOfWork;
using AccountManagement.Domains.EnumModels;
using AccountManagement.Domains.Individual;
using Common.Core.APIResponse;
using MassTransitPublisher.TransitModels.SyncKeycloak;
using Microsoft.Extensions.Options;
using System.Text.Json;
using SystemManagement.Domains.EnumModels;
using SystemManagement.Domains.Information;

namespace AccountManagement.API.Consumers
{
    public class SyncKeycloakInfoConsumer : IConsumer<SyncKeycloakInfo>
    {
        #region "Properties of SyncKeycloakInfoConsumer"
        private readonly ILogger<SyncKeycloakInfoConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IKeycloakAdminService _keycloakAdminService;
        private readonly AppConfig _appConfig;
        private List<SystemInfo>? _cachedSystemInfos;
        #endregion

        #region "Constructor"
        public SyncKeycloakInfoConsumer(
            ILogger<SyncKeycloakInfoConsumer> logger,
            IServiceScopeFactory scopeFactory,
            IHttpClientFactory httpClientFactory,
            IKeycloakAdminService keycloakAdminService,
            IOptionsSnapshot<AppConfig> appConfig)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _scopeFactory = scopeFactory;
            _httpClientFactory = httpClientFactory;
            _keycloakAdminService = keycloakAdminService;
            _appConfig = appConfig.Value ?? throw new ArgumentNullException(nameof(appConfig));
        }
        #endregion

        #region "Consume function"
        public async Task Consume(ConsumeContext<SyncKeycloakInfo> context)
        {
            try
            {
                var command = context.Message;
                _logger.LogInformation("Received SyncKeycloakInfo message: {SyncTypeId}", command.SyncTypeId);

                // Get all system infos from SystemManagement API
                var systemInfos = await GetAllSystemInfosAsync();
                if (systemInfos == null || !systemInfos.Any())
                {
                    _logger.LogWarning("No system infos available for Keycloak sync");
                }

                switch (command.SyncTypeId)
                {
                    case EnumSyncKeyCloakType.AddOrUpdateAccountGroup:
                        await SyncAccountGroupInfoAsync(command.SyncAccountGroupInfo, systemInfos);
                        break;
                    case EnumSyncKeyCloakType.DeleteAccountGroup:
                        await DeleteAccountGroupAsync(command.SyncAccountGroupInfo, systemInfos);
                        break;
                    case EnumSyncKeyCloakType.AddOrUpdateAccount:
                        await SyncAccountInfoAsync(command.SyncAccountInfo, systemInfos);
                        break;
                    case EnumSyncKeyCloakType.DeleteAccount:
                        await DeleteAccountAsync(command.SyncAccountInfo, systemInfos);
                        break;
                    case EnumSyncKeyCloakType.ChangePassword:
                        await ChangePasswordAsync(command.SyncChangePasswordInfo, systemInfos);
                        break;
                    default:
                        _logger.LogWarning("Unknown SyncTypeId: {SyncTypeId}", command.SyncTypeId);
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while consuming SyncKeycloakInfo message: {Message}", ex.Message);
            }
        }
        #endregion

        #region "Private Methods - Get System Infos"
        private async Task<List<SystemInfo>?> GetAllSystemInfosAsync()
        {
            // Use cached data if available
            if (_cachedSystemInfos != null && _cachedSystemInfos.Any())
            {
                return _cachedSystemInfos;
            }

            try
            {
                var client = _httpClientFactory.CreateClient(LeusHTTPClientName.SystemManagement);
                var baseUrl = _appConfig.ServiceUrls.SystemManagementUrl?.TrimEnd('/');

                if (string.IsNullOrEmpty(baseUrl))
                {
                    _logger.LogError("SystemManagementUrl is not configured");
                    return null;
                }

                var requestUrl = $"{baseUrl}/api/internal/InternalSystem/GetAllSystemInfos";
                _logger.LogDebug("Calling SystemManagement API: {Url}", requestUrl);

                var response = await client.GetAsync(requestUrl);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get system infos: {StatusCode}", response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<SystemInfo>>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResponse?.Data != null)
                {
                    _cachedSystemInfos = apiResponse.Data;
                    _logger.LogInformation("Retrieved {Count} system infos from SystemManagement API", apiResponse.Data.Count);
                }

                return apiResponse?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling SystemManagement API: {Message}", ex.Message);
                return null;
            }
        }

        private string? GetRealmForSystem(List<SystemInfo>? systemInfos, int systemId)
        {
            var realm = systemInfos?
                .FirstOrDefault(s => s.SystemInfoId == systemId)?
                .GetInfoExtraByKey(eSystemInformationKey.Realm);

            if (!string.IsNullOrWhiteSpace(realm))
            {
                return realm;
            }

            if (!string.IsNullOrWhiteSpace(_appConfig.KeycloakDefaultRealm))
            {
                _logger.LogWarning(
                    "Realm for SystemId {SystemId} not found from SystemManagement API. Falling back to default realm {Realm}",
                    systemId,
                    _appConfig.KeycloakDefaultRealm);
                return _appConfig.KeycloakDefaultRealm;
            }

            return null;
        }
        #endregion

        #region "Private Methods - Sync Operations"
        private async Task SyncAccountGroupInfoAsync(SyncKeycloakAccountGroupInfo? syncInfo, List<SystemInfo>? systemInfos)
        {
            if (syncInfo == null)
            {
                _logger.LogWarning("SyncAccountGroupInfo is null");
                return;
            }

            _logger.LogInformation("Syncing AccountGroup {AccountGroupInfoId} to Keycloak", syncInfo.AccountGroupInfoId);

            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                    var accountGroupInfo = await uow.AccountGroupRepository.GetAccountGroupById(syncInfo.AccountGroupInfoId);

                    if (accountGroupInfo == null)
                    {
                        _logger.LogWarning("AccountGroup {AccountGroupInfoId} not found in database", syncInfo.AccountGroupInfoId);
                        return;
                    }

                    var accountGroupSystemRoles = await uow.PrivilegeRepository.GetAccountGroupSystemRolesByAccountGroupId(syncInfo.AccountGroupInfoId);
                    var roleNames = accountGroupSystemRoles?.Select(r => r.Role ?? string.Empty).Where(n => !string.IsNullOrEmpty(n)).ToList();

                    // 1. Remove group from systems that are no longer associated
                    foreach (var removedSystemId in syncInfo.RemovedSystemIds)
                    {
                        var realm = GetRealmForSystem(systemInfos, removedSystemId);
                        if (!string.IsNullOrEmpty(realm))
                        {
                            await RemoveGroupFromKeycloakRealmAsync(accountGroupInfo, realm);
                            _logger.LogInformation("Removed AccountGroup {AccountGroupInfoId} from realm {Realm}", syncInfo.AccountGroupInfoId, realm);
                        }
                    }

                    // 2. Add or update group in Keycloak for currently associated systems
                    foreach (var systemId in syncInfo.SystemAccessIds)
                    {
                        var realm = GetRealmForSystem(systemInfos, systemId);
                        if (!string.IsNullOrEmpty(realm))
                        {
                            await AddOrUpdateGroupToKeycloakRealmAsync(accountGroupInfo, realm, roleNames);
                            _logger.LogInformation("Synced AccountGroup {AccountGroupInfoId} to realm {Realm}", syncInfo.AccountGroupInfoId, realm);
                        }
                    }

                    _logger.LogInformation("Successfully synced AccountGroup {AccountGroupInfoId} to Keycloak", syncInfo.AccountGroupInfoId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to sync AccountGroup {AccountGroupInfoId}: {Message}", syncInfo.AccountGroupInfoId, ex.Message);
                }
            }
        }

        private async Task DeleteAccountGroupAsync(SyncKeycloakAccountGroupInfo? syncInfo, List<SystemInfo>? systemInfos)
        {
            if (syncInfo == null)
            {
                _logger.LogWarning("SyncAccountGroupInfo is null");
                return;
            }

            _logger.LogInformation("Deleting AccountGroup {AccountGroupInfoId} from Keycloak", syncInfo.AccountGroupInfoId);

            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                    var accountGroupInfo = await uow.AccountGroupRepository.GetAccountGroupById(syncInfo.AccountGroupInfoId);

                    if (accountGroupInfo == null && string.IsNullOrWhiteSpace(syncInfo.GroupCode))
                    {
                        _logger.LogWarning("AccountGroup {AccountGroupInfoId} not found, using ID as group name", syncInfo.AccountGroupInfoId);
                    }

                    var groupName = syncInfo.GroupCode ?? accountGroupInfo?.Code ?? syncInfo.AccountGroupInfoId.ToString();

                    foreach (var systemId in syncInfo.SystemAccessIds)
                    {
                        var realm = GetRealmForSystem(systemInfos, systemId);
                        if (!string.IsNullOrEmpty(realm))
                        {
                            // Remove all users from group first
                            await _keycloakAdminService.RemoveUsersFromGroupAsync(realm, groupName);
                            // Then delete the group
                            await _keycloakAdminService.DeleteGroupAsync(realm, groupName);
                            _logger.LogInformation("Deleted group {GroupName} from realm {Realm}", groupName, realm);
                        }
                    }

                    _logger.LogInformation("Successfully deleted AccountGroup {AccountGroupInfoId} from Keycloak", syncInfo.AccountGroupInfoId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to delete AccountGroup {AccountGroupInfoId}: {Message}", syncInfo.AccountGroupInfoId, ex.Message);
                }
            }
        }

        private async Task SyncAccountInfoAsync(SyncKeycloakAccountInfo? syncInfo, List<SystemInfo>? systemInfos)
        {
            if (syncInfo == null)
            {
                _logger.LogWarning("SyncAccountInfo is null");
                return;
            }

            _logger.LogInformation("Syncing Account {AccountInfoId} ({UserName}) to Keycloak", syncInfo.AccountInfoId, syncInfo.UserName);

            using (var scope = _scopeFactory.CreateScope())
            {
                try
                {
                    var uow = scope.ServiceProvider.GetRequiredService<IAccountManagementUoW>();
                    var accountInfo = await uow.AccountRepository.GetAccountById(syncInfo.AccountInfoId);

                    if (accountInfo == null)
                    {
                        _logger.LogWarning("Account {AccountInfoId} not found in database", syncInfo.AccountInfoId);
                        return;
                    }

                    // Get email and other attributes from extras
                    var email = accountInfo.GetInformationValueOrDefaultByKey(eAccountInformationKey.Email);
                    var firstName = accountInfo.GetInformationValueOrDefaultByKey(eAccountInformationKey.FullName);
                    var lastName = accountInfo.GetInformationValueOrDefaultByKey(eAccountInformationKey.FullName);

                    var attributes = new Dictionary<string, List<string>>
                    {
                        { "accountInfoId", new List<string> { syncInfo.AccountInfoId.ToString() } },
                        { "organizationInfoId", new List<string> { accountInfo.OrganizationInfoId.ToString() } }
                    };

                    // Get all realms where user should exist (based on their groups)
                    var realmsToSync = new HashSet<string>();
                    foreach (var groupId in syncInfo.AccountGroupInfoIds)
                    {
                        var groupInfo = await uow.AccountGroupRepository.GetAccountGroupById(groupId);
                        if (groupInfo != null)
                        {
                            var systemAccessValue = groupInfo.GetInformationValueOrDefaultByKey(eAccountGroupInformationKey.SystemAccess);
                            if (!string.IsNullOrEmpty(systemAccessValue))
                            {
                                var systemIds = systemAccessValue.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                    .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
                                    .Where(id => id > 0);

                                foreach (var systemId in systemIds)
                                {
                                    var realm = GetRealmForSystem(systemInfos, systemId);
                                    if (!string.IsNullOrEmpty(realm))
                                    {
                                        realmsToSync.Add(realm);
                                    }
                                }
                            }
                        }
                    }

                    if (!realmsToSync.Any() && !string.IsNullOrWhiteSpace(_appConfig.KeycloakDefaultRealm))
                    {
                        realmsToSync.Add(_appConfig.KeycloakDefaultRealm);
                        _logger.LogWarning(
                            "No realms resolved for Account {AccountInfoId}. Falling back to default realm {Realm}",
                            syncInfo.AccountInfoId,
                            _appConfig.KeycloakDefaultRealm);
                    }

                    if (!realmsToSync.Any())
                    {
                        _logger.LogWarning(
                            "Skip syncing Account {AccountInfoId} because no target realm could be resolved",
                            syncInfo.AccountInfoId);
                        return;
                    }

                    // Sync user to each realm
                    foreach (var realm in realmsToSync)
                    {
                        // Create or update user
                        var password = syncInfo.IsPasswordSet ? syncInfo.Password : null;
                        await _keycloakAdminService.CreateOrUpdateUserAsync(
                            realm,
                            syncInfo.UserName ?? string.Empty,
                            email,
                            firstName,
                            lastName,
                            attributes,
                            password);

                        // Add user to groups
                        foreach (var groupId in syncInfo.AccountGroupInfoIds)
                        {
                            var groupInfo = await uow.AccountGroupRepository.GetAccountGroupById(groupId);
                            if (groupInfo != null)
                            {
                                var groupName = groupInfo.Code ?? groupId.ToString();
                                await _keycloakAdminService.AddUserToGroupAsync(realm, syncInfo.UserName ?? string.Empty, groupName);
                            }
                        }

                        // Remove user from removed groups
                        foreach (var removedGroupId in syncInfo.RemovedAccountGroupInfoIds)
                        {
                            var groupInfo = await uow.AccountGroupRepository.GetAccountGroupById(removedGroupId);
                            var groupName = groupInfo?.Code ?? removedGroupId.ToString();
                            await _keycloakAdminService.RemoveUserFromGroupAsync(realm, syncInfo.UserName ?? string.Empty, groupName);
                        }
                    }

                    _logger.LogInformation("Successfully synced Account {AccountInfoId} to Keycloak", syncInfo.AccountInfoId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to sync Account {AccountInfoId}: {Message}", syncInfo.AccountInfoId, ex.Message);
                }
            }
        }

        private async Task DeleteAccountAsync(SyncKeycloakAccountInfo? syncInfo, List<SystemInfo>? systemInfos)
        {
            if (syncInfo == null)
            {
                _logger.LogWarning("SyncAccountInfo is null");
                return;
            }

            _logger.LogInformation("Deleting Account {AccountInfoId} from Keycloak", syncInfo.AccountInfoId);

            try
            {
                // Delete from all available realms
                if (systemInfos != null)
                {
                    foreach (var systemInfo in systemInfos)
                    {
                        var realm = systemInfo.GetInfoExtraByKey(eSystemInformationKey.Realm);
                        if (!string.IsNullOrEmpty(realm) && !string.IsNullOrEmpty(syncInfo.UserName))
                        {
                            await _keycloakAdminService.DeleteUserAsync(realm, syncInfo.UserName);
                        }
                    }
                }

                _logger.LogInformation("Successfully deleted Account {AccountInfoId} from Keycloak", syncInfo.AccountInfoId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete Account {AccountInfoId}: {Message}", syncInfo.AccountInfoId, ex.Message);
            }
        }

        private async Task ChangePasswordAsync(SyncKeycloakChangePasswordInfo? syncInfo, List<SystemInfo>? systemInfos)
        {
            if (syncInfo == null)
            {
                _logger.LogWarning("SyncChangePasswordInfo is null");
                return;
            }

            _logger.LogInformation("Changing password for Account {AccountInfoId} ({Username}) in Keycloak", syncInfo.AccountInfoId, syncInfo.Username);

            try
            {
                // Change password in all available realms
                if (systemInfos != null && !string.IsNullOrEmpty(syncInfo.Username) && !string.IsNullOrEmpty(syncInfo.NewPassword))
                {
                    foreach (var systemInfo in systemInfos)
                    {
                        var realm = systemInfo.GetInfoExtraByKey(eSystemInformationKey.Realm);
                        if (!string.IsNullOrEmpty(realm))
                        {
                            await _keycloakAdminService.SetUserPasswordAsync(realm, syncInfo.Username, syncInfo.NewPassword);
                        }
                    }
                }

                _logger.LogInformation("Successfully changed password for Account {AccountInfoId} in Keycloak", syncInfo.AccountInfoId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to change password for Account {AccountInfoId}: {Message}", syncInfo.AccountInfoId, ex.Message);
            }
        }
        #endregion

        #region "Private Helper Methods"
        private async Task RemoveGroupFromKeycloakRealmAsync(AccountGroupInfo accountGroupInfo, string realm)
        {
            var groupName = accountGroupInfo.Code ?? accountGroupInfo.AccountGroupInfoId.ToString();

            // Remove all users from the group first
            await _keycloakAdminService.RemoveUsersFromGroupAsync(realm, groupName);

            // Then delete the group
            await _keycloakAdminService.DeleteGroupAsync(realm, groupName);
        }

        private async Task AddOrUpdateGroupToKeycloakRealmAsync(AccountGroupInfo accountGroupInfo, string realm, List<string>? roleNames)
        {
            await _keycloakAdminService.CreateOrUpdateGroupAsync(realm, accountGroupInfo, roleNames);
        }
        #endregion
    }
}