using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace KeycloakSyncTool.Services;

public class KeycloakAdminService
{
    private readonly HttpClient _httpClient;
    private readonly string _serverUrl;
    private readonly string _realm;
    private readonly string _adminUsername;
    private readonly string _adminPassword;
    private string? _accessToken;
    private DateTime _tokenExpiry = DateTime.MinValue;

    public KeycloakAdminService(
        HttpClient httpClient,
        string serverUrl,
        string realm,
        string adminUsername,
        string adminPassword)
    {
        _httpClient = httpClient;
        _serverUrl = serverUrl.TrimEnd('/');
        _realm = realm;
        _adminUsername = adminUsername;
        _adminPassword = adminPassword;
    }

    private async Task EnsureAuthenticatedAsync()
    {
        if (!string.IsNullOrEmpty(_accessToken) && DateTime.Now < _tokenExpiry)
        {
            return;
        }

        // Auth vào master realm nếu dùng master admin, hoặc target realm nếu dùng realm admin
        var authRealm = _adminUsername == "admin" ? "master" : _realm;
        var tokenEndpoint = $"{_serverUrl}/realms/{authRealm}/protocol/openid-connect/token";

        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("grant_type", "password"),
            new KeyValuePair<string, string>("client_id", "admin-cli"),
            new KeyValuePair<string, string>("username", _adminUsername),
            new KeyValuePair<string, string>("password", _adminPassword)
        });

        var response = await _httpClient.PostAsync(tokenEndpoint, content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to authenticate to Keycloak at {tokenEndpoint}: {response.StatusCode} - {error}");
        }

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
        _accessToken = tokenResponse?.AccessToken;
        _tokenExpiry = DateTime.Now.AddSeconds(tokenResponse?.ExpiresIn ?? 300 - 60); // Refresh 1 min early

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _accessToken);
    }

    // Group Management
    public async Task<string?> CreateGroupAsync(string name, Dictionary<string, List<string>>? attributes = null)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/groups";

        // Use explicit class for proper JSON serialization
        var groupPayload = new KeycloakGroupPayload
        {
            Name = name,
            Attributes = attributes ?? new Dictionary<string, List<string>>()
        };

        var response = await _httpClient.PostAsJsonAsync(url, groupPayload);

        if (response.IsSuccessStatusCode)
        {
            var location = response.Headers.Location?.ToString();
            return location?.Split('/').LastOrDefault();
        }

        // Group might already exist
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            Console.WriteLine($"    Group '{name}' already exists (409 Conflict), fetching existing...");
            var existingGroup = await GetGroupByCodeAsync(name);
            return existingGroup?.Id;
        }

        // Log error details
        var errorContent = await response.Content.ReadAsStringAsync();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"    Failed to create group '{name}': {response.StatusCode}");
        Console.WriteLine($"    Error: {errorContent}");
        Console.ResetColor();

        return null;
    }

    public async Task<KeycloakGroup?> GetGroupByCodeAsync(string name)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/groups?search={Uri.EscapeDataString(name)}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var groups = await response.Content.ReadFromJsonAsync<List<KeycloakGroup>>();
        return groups?.FirstOrDefault(g => g.Name == name);
    }

    public async Task<bool> UpdateGroupAttributesAsync(string groupId, Dictionary<string, List<string>> attributes)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/groups/{groupId}";

        // Use explicit class for proper JSON serialization
        var updatePayload = new KeycloakUserAttributesPayload
        {
            Attributes = attributes
        };

        var response = await _httpClient.PutAsJsonAsync(url, updatePayload);
        return response.IsSuccessStatusCode;
    }

    // User Management
    public async Task<string?> CreateUserAsync(string username, string email, string firstName, string lastName, bool enabled = true, Dictionary<string, List<string>>? attributes = null)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users";

        // Use explicit class for proper JSON serialization
        var userPayload = new KeycloakUserPayload
        {
            Username = username,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            Enabled = enabled,
            EmailVerified = true,
            Attributes = attributes ?? new Dictionary<string, List<string>>()
        };

        var response = await _httpClient.PostAsJsonAsync(url, userPayload);

        if (response.IsSuccessStatusCode)
        {
            var location = response.Headers.Location?.ToString();
            return location?.Split('/').LastOrDefault();
        }

        // User might already exist
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            Console.WriteLine($"    User '{username}' already exists (409 Conflict), fetching existing...");
            var existingUser = await GetUserByUsernameAsync(username);
            return existingUser?.Id;
        }

        // Log error details
        var errorContent = await response.Content.ReadAsStringAsync();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"    Failed to create user '{username}': {response.StatusCode}");
        Console.WriteLine($"    Error: {errorContent}");
        Console.ResetColor();

        return null;
    }

    public async Task<KeycloakUser?> GetUserByUsernameAsync(string username)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users?username={Uri.EscapeDataString(username)}&exact=true";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var users = await response.Content.ReadFromJsonAsync<List<KeycloakUser>>();
        return users?.FirstOrDefault();
    }

    public async Task<KeycloakUserWithAttributes?> GetUserWithAttributesAsync(string userId)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users/{userId}";

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<KeycloakUserWithAttributes>();
    }

    public async Task<bool> UpdateUserAsync(
        string userId,
        string? email,
        string? firstName,
        string? lastName,
        Dictionary<string, List<string>>? attributes = null)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users/{userId}";

        var updatePayload = new KeycloakUserPayload
        {
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            EmailVerified = true,
            Attributes = attributes ?? new Dictionary<string, List<string>>()
        };

        var response = await _httpClient.PutAsJsonAsync(url, updatePayload);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"    ✗ Failed to update user: {response.StatusCode}");
            Console.WriteLine($"    Error: {error}");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"    ✓ User updated successfully (email/name/attributes)");
            Console.ResetColor();
        }

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateUserAttributesAsync(string userId, Dictionary<string, List<string>> attributes)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users/{userId}";

        // Use explicit class for proper JSON serialization
        var updatePayload = new KeycloakUserAttributesPayload
        {
            Attributes = attributes
        };

        var response = await _httpClient.PutAsJsonAsync(url, updatePayload);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"    ✗ Failed to update user attributes: {response.StatusCode}");
            Console.WriteLine($"    Error: {error}");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"    ✓ Attributes updated successfully");
            Console.ResetColor();
        }

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SetUserPasswordAsync(string userId, string password, bool temporary = false)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users/{userId}/reset-password";

        var credential = new
        {
            type = "password",
            value = password,
            temporary = temporary
        };

        var response = await _httpClient.PutAsJsonAsync(url, credential);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> AddUserToGroupAsync(string userId, string groupId)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users/{userId}/groups/{groupId}";

        var response = await _httpClient.PutAsync(url, null);
        return response.IsSuccessStatusCode;
    }

    // Role Management
    public async Task<bool> CreateRealmRoleAsync(string roleName, string? description = null)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/roles";

        var role = new
        {
            name = roleName,
            description = description ?? roleName
        };

        var response = await _httpClient.PostAsJsonAsync(url, role);

        // 409 Conflict means role already exists, which is OK
        return response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Conflict;
    }

    public async Task<KeycloakRole?> GetRealmRoleAsync(string roleName)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/roles/{Uri.EscapeDataString(roleName)}";

        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<KeycloakRole>();
    }

    public async Task<bool> AssignRealmRolesToGroupAsync(string groupId, List<string> roleNames)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/groups/{groupId}/role-mappings/realm";

        var roles = new List<KeycloakRole>();
        foreach (var roleName in roleNames)
        {
            var role = await GetRealmRoleAsync(roleName);
            if (role != null)
            {
                roles.Add(role);
            }
        }

        if (!roles.Any())
            return false;

        var response = await _httpClient.PostAsJsonAsync(url, roles);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> AssignRealmRolesToUserAsync(string userId, List<string> roleNames)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users/{userId}/role-mappings/realm";

        var roles = new List<KeycloakRole>();
        foreach (var roleName in roleNames)
        {
            var role = await GetRealmRoleAsync(roleName);
            if (role != null)
            {
                roles.Add(role);
            }
        }

        if (!roles.Any())
            return false;

        var response = await _httpClient.PostAsJsonAsync(url, roles);
        return response.IsSuccessStatusCode;
    }

    // Client Roles Management
    public async Task<string?> GetClientIdByClientIdAsync(string clientId)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/clients?clientId={Uri.EscapeDataString(clientId)}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var clients = await response.Content.ReadFromJsonAsync<List<KeycloakClient>>();
        return clients?.FirstOrDefault()?.Id;
    }

    public async Task<bool> CreateClientRoleAsync(string clientUuid, string roleName, string? description = null)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/clients/{clientUuid}/roles";

        var role = new
        {
            name = roleName,
            description = description ?? roleName
        };

        var response = await _httpClient.PostAsJsonAsync(url, role);

        // 409 Conflict means role already exists, which is OK
        return response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Conflict;
    }

    // Delete Operations
    public async Task<bool> DeleteUserAsync(string userId)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users/{userId}";

        var response = await _httpClient.DeleteAsync(url);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteGroupAsync(string groupId)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/groups/{groupId}";

        var response = await _httpClient.DeleteAsync(url);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteRealmRoleAsync(string roleName)
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/roles/{Uri.EscapeDataString(roleName)}";

        var response = await _httpClient.DeleteAsync(url);
        return response.IsSuccessStatusCode;
    }

    // Get All Operations
    public async Task<List<KeycloakUser>> GetAllUsersAsync()
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/users?max=10000";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<KeycloakUser>>() ?? new List<KeycloakUser>();
    }

    public async Task<List<KeycloakGroup>> GetAllGroupsAsync()
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/groups?max=10000";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<KeycloakGroup>>() ?? new List<KeycloakGroup>();
    }

    public async Task<List<KeycloakRole>> GetAllRealmRolesAsync()
    {
        await EnsureAuthenticatedAsync();
        var url = $"{_serverUrl}/admin/realms/{_realm}/roles";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<KeycloakRole>>() ?? new List<KeycloakRole>();
    }

    // Realm Configuration
    public async Task<bool> EnableUnmanagedAttributesAsync(bool verbose = false)
    {
        await EnsureAuthenticatedAsync();

        var getUrl = $"{_serverUrl}/admin/realms/{_realm}/users/profile";
        var getResponse = await _httpClient.GetAsync(getUrl);

        if (!getResponse.IsSuccessStatusCode)
        {
            if (verbose) Console.WriteLine($"Failed to get user profile: {getResponse.StatusCode}");
            return false;
        }

        var profileJson = await getResponse.Content.ReadAsStringAsync();
        if (verbose) Console.WriteLine($"Current User Profile: {profileJson}");

        // Parse and modify to enable unmanaged attributes
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(profileJson);
            var root = doc.RootElement;

            // Check if unmanagedAttributePolicy exists and is already enabled
            if (root.TryGetProperty("unmanagedAttributePolicy", out var policy))
            {
                var currentPolicy = policy.GetString();
                if (verbose) Console.WriteLine($"Current unmanagedAttributePolicy: {currentPolicy}");

                if (currentPolicy == "ENABLED" || currentPolicy == "ADMIN_EDIT")
                {
                    return true;
                }
            }

            // Modify the profile to enable unmanaged attributes
            var updatedProfile = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(profileJson)
                ?? new Dictionary<string, object>();

            updatedProfile["unmanagedAttributePolicy"] = "ENABLED";

            var putUrl = $"{_serverUrl}/admin/realms/{_realm}/users/profile";
            var putResponse = await _httpClient.PutAsJsonAsync(putUrl, updatedProfile);

            if (putResponse.IsSuccessStatusCode)
            {
                if (verbose)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✓ Unmanaged attributes enabled successfully!");
                    Console.ResetColor();
                }
                return true;
            }
            else
            {
                var error = await putResponse.Content.ReadAsStringAsync();
                if (verbose)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Failed to update user profile: {putResponse.StatusCode}");
                    Console.WriteLine($"Error: {error}");
                    Console.ResetColor();
                }
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error updating user profile: {ex.Message}");
            Console.ResetColor();
            return false;
        }
    }

    public async Task<string?> GetKeycloakVersionAsync()
    {
        try
        {
            var url = $"{_serverUrl}/";
            var response = await _httpClient.GetAsync(url);

            // Try to get version from server info
            await EnsureAuthenticatedAsync();
            var infoUrl = $"{_serverUrl}/admin/serverinfo";
            var infoResponse = await _httpClient.GetAsync(infoUrl);

            if (infoResponse.IsSuccessStatusCode)
            {
                var json = await infoResponse.Content.ReadAsStringAsync();
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("systemInfo", out var systemInfo))
                {
                    if (systemInfo.TryGetProperty("version", out var version))
                    {
                        return version.GetString();
                    }
                }
            }

            return "Unknown";
        }
        catch
        {
            return "Unknown";
        }
    }
}

// Models
public class TokenResponse
{
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }
}

public class KeycloakGroup
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("path")]
    public string? Path { get; set; }

    [JsonPropertyName("attributes")]
    public Dictionary<string, List<string>>? Attributes { get; set; }
}

public class KeycloakUser
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }
}

public class KeycloakUserWithAttributes : KeycloakUser
{
    [JsonPropertyName("attributes")]
    public Dictionary<string, List<string>>? Attributes { get; set; }
}

public class KeycloakRole
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("composite")]
    public bool Composite { get; set; }
}

public class KeycloakClient
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("clientId")]
    public string? ClientId { get; set; }
}

public class KeycloakUserPayload
{
    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    [JsonPropertyName("emailVerified")]
    public bool EmailVerified { get; set; }

    [JsonPropertyName("attributes")]
    public Dictionary<string, List<string>>? Attributes { get; set; }
}

public class KeycloakUserAttributesPayload
{
    [JsonPropertyName("attributes")]
    public Dictionary<string, List<string>>? Attributes { get; set; }
}

public class KeycloakGroupPayload
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("attributes")]
    public Dictionary<string, List<string>>? Attributes { get; set; }
}
