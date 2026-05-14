using AccountManagement.Domains.Individual;
using AppSetting.Models;
using AccountManagement.Domains.Keycloak;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace AccountManagement.API.Services.Keycloak
{
    public interface IKeycloakAdminService
    {
        Task<bool> CreateOrUpdateGroupAsync(string realm, AccountGroupInfo accountGroup, List<string>? roles = null);
        Task<bool> DeleteGroupAsync(string realm, string groupName);
        Task<bool> RemoveUsersFromGroupAsync(string realm, string groupName);
        Task<string?> GetGroupIdByNameAsync(string realm, string groupName);

        Task<bool> CreateOrUpdateUserAsync(string realm, string username, string? email, string? firstName, string? lastName,
            Dictionary<string, List<string>>? attributes = null, string? password = null);
        Task<bool> DeleteUserAsync(string realm, string username);
        Task<bool> AddUserToGroupAsync(string realm, string username, string groupName);
        Task<bool> RemoveUserFromGroupAsync(string realm, string username, string groupName);
        Task<bool> SetUserPasswordAsync(string realm, string username, string password);
        Task<string?> GetUserIdByUsernameAsync(string realm, string username);
    }

    public class KeycloakAdminService : IKeycloakAdminService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<KeycloakAdminService> _logger;
        private readonly KeyCloakSetting _keycloakSettings;
        private string? _accessToken;
        private DateTime _tokenExpiry = DateTime.MinValue;
        private readonly object _tokenLock = new();

        public KeycloakAdminService(
            IHttpClientFactory httpClientFactory,
            ILogger<KeycloakAdminService> logger,
            IOptionsSnapshot<AppConfig> appConfig)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _keycloakSettings = appConfig.Value?.KeyCloak ?? throw new ArgumentNullException(nameof(appConfig));
        }

        #region Authentication
        private async Task<HttpClient> GetAuthenticatedClientAsync(string realm)
        {
            var client = _httpClientFactory.CreateClient(LeusHTTPClientName.Keycloak);

            lock (_tokenLock)
            {
                if (!string.IsNullOrEmpty(_accessToken) && DateTime.Now < _tokenExpiry)
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    return client;
                }
            }

            // Auth v�o master realm n?u d�ng master admin
            var authRealm = _keycloakSettings.AdminUsername == "admin" ? "master" : realm;
            var tokenEndpoint = $"{_keycloakSettings.ServerUrl?.TrimEnd('/')}/realms/{authRealm}/protocol/openid-connect/token";

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("client_id", "admin-cli"),
                new KeyValuePair<string, string>("username", _keycloakSettings.AdminUsername ?? "admin"),
                new KeyValuePair<string, string>("password", _keycloakSettings.AdminPassword ?? string.Empty)
            });

            var response = await client.PostAsync(tokenEndpoint, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to authenticate to Keycloak at {Endpoint}: {StatusCode} - {Error}",
                    tokenEndpoint, response.StatusCode, error);
                throw new Exception($"Failed to authenticate to Keycloak: {response.StatusCode}");
            }

            var tokenResponse = await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>();

            lock (_tokenLock)
            {
                _accessToken = tokenResponse?.AccessToken;
                _tokenExpiry = DateTime.Now.AddSeconds((tokenResponse?.ExpiresIn ?? 300) - 60);
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            return client;
        }

        private string GetBaseUrl()
        {
            // Extract base URL from ServerUrl (remove /realms/xxx if present)
            var serverUrl = _keycloakSettings.ServerUrl?.TrimEnd('/') ?? string.Empty;
            var realmsIndex = serverUrl.IndexOf("/realms/");
            if (realmsIndex > 0)
            {
                return serverUrl.Substring(0, realmsIndex);
            }
            return serverUrl;
        }
        #endregion

        #region Group Management
        public async Task<bool> CreateOrUpdateGroupAsync(string realm, AccountGroupInfo accountGroup, List<string>? roles = null)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();
                var groupName = accountGroup.Code ?? accountGroup.AccountGroupInfoId.ToString();

                // Check if group exists
                var existingGroupId = await GetGroupIdByNameAsync(realm, groupName);

                // Build attributes
                var attributes = new Dictionary<string, List<string>>
                {
                    { "accountGroupInfoId", new List<string> { accountGroup.AccountGroupInfoId.ToString() } },
                    { "groupName", new List<string> { accountGroup.Name ?? string.Empty } },
                    { "roleId", new List<string> { accountGroup.RoleId.ToString() } },
                    { "organizationInfoId", new List<string> { accountGroup.OrganizationInfoId.ToString() } }
                };

                if (existingGroupId == null)
                {
                    // Create new group
                    var url = $"{baseUrl}/admin/realms/{realm}/groups";
                    var groupPayload = new KeycloakGroupPayload
                    {
                        Name = groupName,
                        Attributes = attributes
                    };

                    var response = await client.PostAsJsonAsync(url, groupPayload);

                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        _logger.LogError("Failed to create group {GroupName} in realm {Realm}: {Error}", groupName, realm, error);
                        return false;
                    }

                    _logger.LogInformation("Created group {GroupName} in realm {Realm}", groupName, realm);
                }
                else
                {
                    // Update existing group
                    var url = $"{baseUrl}/admin/realms/{realm}/groups/{existingGroupId}";
                    var updatePayload = new KeycloakGroupPayload
                    {
                        Name = groupName,
                        Attributes = attributes
                    };

                    var response = await client.PutAsJsonAsync(url, updatePayload);

                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        _logger.LogError("Failed to update group {GroupName} in realm {Realm}: {Error}", groupName, realm, error);
                        return false;
                    }

                    _logger.LogInformation("Updated group {GroupName} in realm {Realm}", groupName, realm);
                }

                // Assign roles to group if specified
                if (roles != null && roles.Any())
                {
                    var groupId = existingGroupId ?? await GetGroupIdByNameAsync(realm, groupName);
                    if (groupId != null)
                    {
                        await AssignRolesToGroupAsync(client, baseUrl, realm, groupId, roles);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating/updating group for AccountGroup {AccountGroupId}", accountGroup.AccountGroupInfoId);
                return false;
            }
        }

        public async Task<bool> DeleteGroupAsync(string realm, string groupName)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();

                var groupId = await GetGroupIdByNameAsync(realm, groupName);
                if (groupId == null)
                {
                    _logger.LogWarning("Group {GroupName} not found in realm {Realm}, nothing to delete", groupName, realm);
                    return true;
                }

                var url = $"{baseUrl}/admin/realms/{realm}/groups/{groupId}";
                var response = await client.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Deleted group {GroupName} from realm {Realm}", groupName, realm);
                    return true;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to delete group {GroupName} from realm {Realm}: {Error}", groupName, realm, error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting group {GroupName} from realm {Realm}", groupName, realm);
                return false;
            }
        }

        public async Task<bool> RemoveUsersFromGroupAsync(string realm, string groupName)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();

                var groupId = await GetGroupIdByNameAsync(realm, groupName);
                if (groupId == null)
                {
                    _logger.LogWarning("Group {GroupName} not found in realm {Realm}", groupName, realm);
                    return false;
                }

                // Get all members of the group
                var membersUrl = $"{baseUrl}/admin/realms/{realm}/groups/{groupId}/members";
                var response = await client.GetAsync(membersUrl);

                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }

                var members = await response.Content.ReadFromJsonAsync<List<KeycloakUser>>();

                if (members == null || !members.Any())
                {
                    return true;
                }

                // Remove each member from the group
                foreach (var member in members)
                {
                    if (!string.IsNullOrEmpty(member.Id))
                    {
                        var removeUrl = $"{baseUrl}/admin/realms/{realm}/users/{member.Id}/groups/{groupId}";
                        await client.DeleteAsync(removeUrl);
                        _logger.LogDebug("Removed user {Username} from group {GroupName}", member.Username, groupName);
                    }
                }

                _logger.LogInformation("Removed {Count} users from group {GroupName} in realm {Realm}", members.Count, groupName, realm);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing users from group {GroupName} in realm {Realm}", groupName, realm);
                return false;
            }
        }

        public async Task<string?> GetGroupIdByNameAsync(string realm, string groupName)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();
                var url = $"{baseUrl}/admin/realms/{realm}/groups?search={Uri.EscapeDataString(groupName)}";

                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var groups = await response.Content.ReadFromJsonAsync<List<KeycloakGroup>>();
                return groups?.FirstOrDefault(g => g.Name == groupName)?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting group {GroupName} from realm {Realm}", groupName, realm);
                return null;
            }
        }

        private async Task AssignRolesToGroupAsync(HttpClient client, string baseUrl, string realm, string groupId, List<string> roleNames)
        {
            var url = $"{baseUrl}/admin/realms/{realm}/groups/{groupId}/role-mappings/realm";

            var roles = new List<KeycloakRole>();
            foreach (var roleName in roleNames)
            {
                if (string.IsNullOrWhiteSpace(roleName))
                {
                    continue;
                }

                var role = await GetRealmRoleAsync(client, baseUrl, realm, roleName);

                // If role doesn't exist, create it
                if (role == null)
                {
                    role = await CreateRealmRoleAsync(client, baseUrl, realm, roleName);
                }

                if (role != null)
                {
                    roles.Add(role);
                }
            }

            if (roles.Any())
            {
                await client.PostAsJsonAsync(url, roles);
                _logger.LogDebug("Assigned {Count} roles to group {GroupId}", roles.Count, groupId);
            }
        }

        private async Task<KeycloakRole?> GetRealmRoleAsync(HttpClient client, string baseUrl, string realm, string roleName)
        {
            var url = $"{baseUrl}/admin/realms/{realm}/roles/{Uri.EscapeDataString(roleName)}";
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<KeycloakRole>();
        }

        private async Task<KeycloakRole?> CreateRealmRoleAsync(HttpClient client, string baseUrl, string realm, string roleName)
        {
            try
            {
                var url = $"{baseUrl}/admin/realms/{realm}/roles";
                var rolePayload = new
                {
                    name = roleName,
                    description = $"Auto-created role: {roleName}"
                };

                var response = await client.PostAsJsonAsync(url, rolePayload);

                if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    // Role created or already exists, fetch it
                    var createdRole = await GetRealmRoleAsync(client, baseUrl, realm, roleName);
                    if (createdRole != null)
                    {
                        _logger.LogInformation("Created realm role {RoleName} in realm {Realm}", roleName, realm);
                    }
                    return createdRole;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to create realm role {RoleName} in realm {Realm}: {Error}", roleName, realm, error);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating realm role {RoleName} in realm {Realm}", roleName, realm);
                return null;
            }
        }
        #endregion

        #region User Management
        public async Task<bool> CreateOrUpdateUserAsync(string realm, string username, string? email, string? firstName, string? lastName,
            Dictionary<string, List<string>>? attributes = null, string? password = null)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();

                var existingUserId = await GetUserIdByUsernameAsync(realm, username);

                var userPayload = new KeycloakUserPayload
                {
                    Username = username,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    Enabled = true,
                    EmailVerified = true,
                    Attributes = attributes ?? new Dictionary<string, List<string>>()
                };

                if (existingUserId == null)
                {
                    // Create new user
                    var url = $"{baseUrl}/admin/realms/{realm}/users";
                    var response = await client.PostAsJsonAsync(url, userPayload);

                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        _logger.LogError("Failed to create user {Username} in realm {Realm}: {Error}", username, realm, error);
                        return false;
                    }

                    existingUserId = await GetUserIdByUsernameAsync(realm, username);
                    _logger.LogInformation("Created user {Username} in realm {Realm}", username, realm);
                }
                else
                {
                    // Update existing user
                    var url = $"{baseUrl}/admin/realms/{realm}/users/{existingUserId}";
                    var response = await client.PutAsJsonAsync(url, userPayload);

                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        _logger.LogError("Failed to update user {Username} in realm {Realm}: {Error}", username, realm, error);
                        return false;
                    }

                    _logger.LogInformation("Updated user {Username} in realm {Realm}", username, realm);
                }

                // Set password if provided
                if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(existingUserId))
                {
                    await SetUserPasswordInternalAsync(client, baseUrl, realm, existingUserId, password);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating/updating user {Username} in realm {Realm}", username, realm);
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(string realm, string username)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();

                var userId = await GetUserIdByUsernameAsync(realm, username);
                if (userId == null)
                {
                    _logger.LogWarning("User {Username} not found in realm {Realm}, nothing to delete", username, realm);
                    return true;
                }

                var url = $"{baseUrl}/admin/realms/{realm}/users/{userId}";
                var response = await client.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Deleted user {Username} from realm {Realm}", username, realm);
                    return true;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to delete user {Username} from realm {Realm}: {Error}", username, realm, error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {Username} from realm {Realm}", username, realm);
                return false;
            }
        }

        public async Task<bool> AddUserToGroupAsync(string realm, string username, string groupName)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();

                var userId = await GetUserIdByUsernameAsync(realm, username);
                var groupId = await GetGroupIdByNameAsync(realm, groupName);

                if (userId == null || groupId == null)
                {
                    _logger.LogWarning("User {Username} or Group {GroupName} not found in realm {Realm}", username, groupName, realm);
                    return false;
                }

                var url = $"{baseUrl}/admin/realms/{realm}/users/{userId}/groups/{groupId}";
                var response = await client.PutAsync(url, null);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Added user {Username} to group {GroupName} in realm {Realm}", username, groupName, realm);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding user {Username} to group {GroupName} in realm {Realm}", username, groupName, realm);
                return false;
            }
        }

        public async Task<bool> RemoveUserFromGroupAsync(string realm, string username, string groupName)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();

                var userId = await GetUserIdByUsernameAsync(realm, username);
                var groupId = await GetGroupIdByNameAsync(realm, groupName);

                if (userId == null || groupId == null)
                {
                    return true; // Nothing to remove
                }

                var url = $"{baseUrl}/admin/realms/{realm}/users/{userId}/groups/{groupId}";
                var response = await client.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Removed user {Username} from group {GroupName} in realm {Realm}", username, groupName, realm);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing user {Username} from group {GroupName} in realm {Realm}", username, groupName, realm);
                return false;
            }
        }

        public async Task<bool> SetUserPasswordAsync(string realm, string username, string password)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();

                var userId = await GetUserIdByUsernameAsync(realm, username);
                if (userId == null)
                {
                    _logger.LogWarning("User {Username} not found in realm {Realm}", username, realm);
                    return false;
                }

                return await SetUserPasswordInternalAsync(client, baseUrl, realm, userId, password);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting password for user {Username} in realm {Realm}", username, realm);
                return false;
            }
        }

        private async Task<bool> SetUserPasswordInternalAsync(HttpClient client, string baseUrl, string realm, string userId, string password)
        {
            var url = $"{baseUrl}/admin/realms/{realm}/users/{userId}/reset-password";
            var credential = new
            {
                type = "password",
                value = password,
                temporary = false
            };

            var response = await client.PutAsJsonAsync(url, credential);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogDebug("Set password for user {UserId} in realm {Realm}", userId, realm);
                return true;
            }

            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to set password for user {UserId} in realm {Realm}: {Error}", userId, realm, error);
            return false;
        }

        public async Task<string?> GetUserIdByUsernameAsync(string realm, string username)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync(realm);
                var baseUrl = GetBaseUrl();
                var url = $"{baseUrl}/admin/realms/{realm}/users?username={Uri.EscapeDataString(username)}&exact=true";

                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var users = await response.Content.ReadFromJsonAsync<List<KeycloakUser>>();
                return users?.FirstOrDefault()?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user {Username} from realm {Realm}", username, realm);
                return null;
            }
        }
        #endregion
    }
}