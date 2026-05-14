using AccountManagement.DataAccess.DataLayer;
using KeycloakSyncTool.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KeycloakSyncTool;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // Setup DI
        var services = new ServiceCollection();
        ConfigureServices(services, configuration);
        var serviceProvider = services.BuildServiceProvider();

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║       KEYCLOAK SYNC TOOL - ACCOUNT MANAGEMENT          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Select an option:");
            Console.WriteLine();
            Console.WriteLine("  1. Sync Account Groups to Keycloak Groups");
            Console.WriteLine("  2. Sync Accounts to Keycloak Users");
            Console.WriteLine("  3. Sync Roles to Keycloak Realm Roles");
            Console.WriteLine("  4. Assign Roles to Groups");
            Console.WriteLine("  5. Full Sync (All of the above)");
            Console.WriteLine("  6. View sync statistics");
            Console.WriteLine("  7. Clear Keycloak Data (DANGER!)");
            Console.WriteLine("  8. Verify User Attributes (Debug)");
            Console.WriteLine("  9. Test Create User with Attributes");
            Console.WriteLine("  A. Enable Custom Attributes (Fix Keycloak 24+)");
            Console.WriteLine("  0. Exit");
            Console.WriteLine();
            Console.Write("Enter your choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await SyncAccountGroupsAsync(serviceProvider);
                        break;
                    case "2":
                        await SyncAccountsAsync(serviceProvider);
                        break;
                    case "3":
                        await SyncRolesAsync(serviceProvider);
                        break;
                    case "4":
                        await AssignRolesToGroupsAsync(serviceProvider);
                        break;
                    case "5":
                        await FullSyncAsync(serviceProvider);
                        break;
                    case "6":
                        await ShowStatisticsAsync(serviceProvider);
                        break;
                    case "7":
                        await ClearDataMenuAsync(serviceProvider);
                        break;
                    case "8":
                        await VerifyUserAttributesAsync(serviceProvider);
                        break;
                    case "9":
                        await TestCreateUserWithAttributesAsync(serviceProvider);
                        break;
                    case "A":
                    case "a":
                        await EnableCustomAttributesAsync(serviceProvider);
                        break;
                    case "0":
                        Console.WriteLine("\nGoodbye!");
                        return;
                    default:
                        Console.WriteLine("\nInvalid choice. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nError: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }

    static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AccountManagement");

        services.AddDbContext<AccountManagementContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.CommandTimeout(300);
                sqlOptions.EnableRetryOnFailure(3);
            }));

        services.AddHttpClient<KeycloakAdminService>(client =>
        {
            client.Timeout = TimeSpan.FromMinutes(5);
        });

        services.AddScoped<KeycloakAdminService>(sp =>
        {
            var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient();
            var serverUrl = configuration["Keycloak:ServerUrl"]!;
            var realm = configuration["Keycloak:Realm"]!;
            var adminUsername = configuration["Keycloak:AdminUsername"]!;
            var adminPassword = configuration["Keycloak:AdminPassword"]!;

            return new KeycloakAdminService(httpClient, serverUrl, realm, adminUsername, adminPassword);
        });
    }

    static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    static async Task SyncAccountGroupsAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🔄 Syncing Account Groups to Keycloak Groups...\n");

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AccountManagementContext>();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        var accountGroups = await dbContext.AccountGroupInfos
            .Where(ag => ag.Active && !ag.Archive)
            .ToListAsync();

        Console.WriteLine($"Found {accountGroups.Count} account groups in database\n");

        int created = 0, existing = 0, failed = 0;

        foreach (var group in accountGroups)
        {
            try
            {
                // Get system access from group extras
                var systemAccessStr = group.GetInformationValueOrDefaultByKey(
                    AccountManagement.Domains.EnumModels.eAccountGroupInformationKey.SystemAccess);

                var attributes = new Dictionary<string, List<string>>
                {
                    { "name", new List<string> { group.Name } },
                    { "accountGroupInfoId", new List<string> { group.AccountGroupInfoId.ToString() } },
                    { "roleId", new List<string> { group.RoleId.ToString() } },
                    { "organizationInfoId", new List<string> { group.OrganizationInfoId.ToString() } },
                    { "systemAccess", new List<string> { systemAccessStr } }
                };

                var groupId = await keycloakService.CreateGroupAsync(group.Code, attributes);

                if (groupId != null)
                {
                    var existingGroup = await keycloakService.GetGroupByCodeAsync(group.Code);
                    if (existingGroup?.Id == groupId)
                    {
                        existing++;

                        // Update attributes for existing group
                        await keycloakService.UpdateGroupAttributesAsync(groupId, attributes);

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"  ⚠ Group already exists: {group.Code} (Name: {group.Name})");
                        Console.WriteLine($"    → Updated SystemAccess: {systemAccessStr}");
                        Console.ResetColor();
                    }
                    else
                    {
                        created++;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"  ✓ Created group: {group.Code} (Name: {group.Name})");
                        Console.WriteLine($"    SystemAccess: {systemAccessStr}");
                        Console.ResetColor();
                    }
                }
                else
                {
                    failed++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  ✗ Failed to create group: {group.Code}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Error creating group {group.Code}: {ex.Message}");
                Console.ResetColor();
            }
        }

        Console.WriteLine($"\n📊 Summary: {created} created, {existing} existing, {failed} failed");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task SyncAccountsAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🔄 Syncing Accounts to Keycloak Users...\n");

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AccountManagementContext>();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        // Ensure Keycloak 24+ allows custom attributes before syncing
        Console.Write("Ensuring unmanaged attributes are enabled in Keycloak... ");
        var attrEnabled = await keycloakService.EnableUnmanagedAttributesAsync();
        if (attrEnabled)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ Could not enable automatically.");
            Console.WriteLine("  → Tab 'Attributes' may not appear for users in Keycloak UI.");
            Console.WriteLine("  → To fix manually: Realm settings → User profile → Unmanaged Attributes → Enabled");
            Console.ResetColor();
        }
        Console.WriteLine();
        var accounts = await dbContext.AccountInfos
            .Include(a => a.AccountInfoExtras)
            .Include(a => a.AccountRelationships)
                .ThenInclude(ar => ar.AccountGroupInfo)
            .Where(a => a.Active && !a.Archive)
            .ToListAsync();

        Console.WriteLine($"Found {accounts.Count} accounts in database\n");

        int created = 0, existing = 0, failed = 0;

        foreach (var account in accounts)
        {
            try
            {
                // Get email and name using enum-based accessor
                var emailFromDb = account.GetInformationValueOrDefaultByKey(
                    AccountManagement.Domains.EnumModels.eAccountInformationKey.Email);
                var email = string.Empty;

                // Validate email format
                if (!string.IsNullOrWhiteSpace(emailFromDb) && IsValidEmail(emailFromDb))
                {
                    email = emailFromDb;
                }
                else
                {
                    email = $"{account.Username}@servibot.local";
                    if (!string.IsNullOrWhiteSpace(emailFromDb))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"    ⚠ Invalid email '{emailFromDb}' for user {account.Username}, using default: {email}");
                        Console.ResetColor();
                    }
                }

                var firstName = account.GetInformationValueOrDefaultByKey(
                    AccountManagement.Domains.EnumModels.eAccountInformationKey.FullName);
                if (string.IsNullOrWhiteSpace(firstName))
                    firstName = account.Username;

                var lastName = account.GetInformationValueOrDefaultByKey(
                    AccountManagement.Domains.EnumModels.eAccountInformationKey.Name);
                if (string.IsNullOrWhiteSpace(lastName))
                    lastName = string.Empty;

                // Prepare user attributes for Keycloak (accountInfoId only, systemAccess comes from groups)
                var userAttributes = new Dictionary<string, List<string>>
                {
                    { "accountInfoId", new List<string> { account.AccountInfoId.ToString() } },
                    { "organizationInfoId", new List<string> { account.OrganizationInfoId.ToString() } }
                };

                var existingUser = await keycloakService.GetUserByUsernameAsync(account.Username);
                if (existingUser?.Id != null)
                {
                    existing++;

                    // Update email, firstName, lastName and attributes for existing user
                    await keycloakService.UpdateUserAsync(existingUser.Id, email, firstName, lastName, userAttributes);

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"  ⚠ User already exists: {account.Username}");
                    Console.WriteLine($"    → Updated email: {email}, firstName: {firstName}, lastName: {lastName}");
                    Console.WriteLine($"    → Updated accountInfoId: {account.AccountInfoId}");
                    Console.WriteLine($"    → Updated organizationInfoId: {account.OrganizationInfoId}");
                    Console.ResetColor();
                }
                else
                {

                    var userId = await keycloakService.CreateUserAsync(
                        account.Username,
                        email,
                        firstName,
                        lastName,
                        enabled: true,
                        attributes: userAttributes);

                    if (userId != null)
                    {
                        created++;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"  ✓ Created user: {account.Username}");
                        Console.WriteLine($"    AccountInfoId: {account.AccountInfoId}");

                        // Explicitly update full profile after create — some Keycloak versions
                        // don't accept email/name/attributes in the POST create request.
                        Console.WriteLine($"    → Setting email, name and attributes explicitly...");
                        var profileUpdated = await keycloakService.UpdateUserAsync(userId, email, firstName, lastName, userAttributes);
                        if (!profileUpdated)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"    ✗ Failed to set profile for user: {account.Username}");
                            Console.ResetColor();
                        }

                        // Set password (using the hashed password from DB or a default)
                        await keycloakService.SetUserPasswordAsync(userId, "Itsvn@123");
                        Console.ResetColor();

                        // Add user to groups
                        foreach (var relationship in account.AccountRelationships)
                        {
                            if (relationship.AccountGroupInfo != null)
                            {
                                var group = await keycloakService.GetGroupByCodeAsync(relationship.AccountGroupInfo.Code);
                                if (group?.Id != null)
                                {
                                    await keycloakService.AddUserToGroupAsync(userId, group.Id);
                                    Console.WriteLine($"    → Added to group: {relationship.AccountGroupInfo.Code}");
                                }
                            }
                        }
                    }
                    else
                    {
                        failed++;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"  ✗ Failed to create user: {account.Username}");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Error creating user {account.Username}: {ex.Message}");
                Console.ResetColor();
            }
        }

        Console.WriteLine($"\n📊 Summary: {created} created, {existing} existing, {failed} failed");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task SyncRolesAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🔄 Syncing Roles to Keycloak Realm Roles...\n");

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AccountManagementContext>();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        var roles = await dbContext.AccountGroupSystemRoles
            .Include(r => r.Permission)
            .Include(r => r.SystemFunction)
            .Where(r => r.Active && !r.Archive && !string.IsNullOrEmpty(r.Role))
            .Select(r => new { r.Role, PermissionName = r.Permission!.Name, SystemFunctionName = r.SystemFunction!.Name })
            .Distinct()
            .ToListAsync();

        Console.WriteLine($"Found {roles.Count} unique roles in database\n");

        int created = 0, existing = 0, failed = 0;

        foreach (var role in roles)
        {
            try
            {
                var description = $"{role.PermissionName} - {role.SystemFunctionName}";
                var success = await keycloakService.CreateRealmRoleAsync(role.Role, description);

                if (success)
                {
                    var existingRole = await keycloakService.GetRealmRoleAsync(role.Role);
                    if (existingRole != null)
                    {
                        existing++;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"  ⚠ Role already exists: {role.Role}");
                    }
                    else
                    {
                        created++;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"  ✓ Created role: {role.Role} ({description})");
                    }
                    Console.ResetColor();
                }
                else
                {
                    failed++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  ✗ Failed to create role: {role.Role}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Error creating role {role.Role}: {ex.Message}");
                Console.ResetColor();
            }
        }

        Console.WriteLine($"\n📊 Summary: {created} created, {existing} existing, {failed} failed");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task AssignRolesToGroupsAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🔄 Assigning Roles to Groups...\n");

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AccountManagementContext>();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        var groupRoles = await dbContext.AccountGroupSystemRoles
            .Include(r => r.AccountGroupInfo)
            .Where(r => r.Active && !r.Archive && !string.IsNullOrEmpty(r.Role))
            .GroupBy(r => r.AccountGroupInfo)
            .ToListAsync();

        Console.WriteLine($"Found {groupRoles.Count} account groups with roles\n");

        int success = 0, failed = 0;

        foreach (var groupRole in groupRoles)
        {
            if (groupRole.Key == null) continue;

            try
            {
                var group = await keycloakService.GetGroupByCodeAsync(groupRole.Key.Code);
                if (group?.Id == null)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"  ⚠ Group not found in Keycloak: {groupRole.Key.Code}");
                    Console.ResetColor();
                    continue;
                }

                var roleNames = groupRole.Select(r => r.Role).Distinct().ToList();
                var assigned = await keycloakService.AssignRealmRolesToGroupAsync(group.Id, roleNames);

                if (assigned)
                {
                    success++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  ✓ Assigned {roleNames.Count} roles to group: {groupRole.Key.Code}");
                    Console.ResetColor();
                    foreach (var roleName in roleNames)
                    {
                        Console.WriteLine($"    → {roleName}");
                    }
                }
                else
                {
                    failed++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  ✗ Failed to assign roles to group: {groupRole.Key.Name}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Error assigning roles to {groupRole.Key.Name}: {ex.Message}");
                Console.ResetColor();
            }
        }

        Console.WriteLine($"\n📊 Summary: {success} succeeded, {failed} failed");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task FullSyncAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🔄 Starting Full Sync...\n");
        Console.WriteLine("This will execute all sync operations in sequence.\n");
        Console.Write("Continue? (Y/N): ");

        var confirm = Console.ReadLine()?.ToUpperInvariant();
        if (confirm != "Y")
        {
            Console.WriteLine("Cancelled.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        await SyncAccountGroupsAsync(serviceProvider);
        Console.WriteLine("\n" + new string('─', 60) + "\n");

        await SyncRolesAsync(serviceProvider);
        Console.WriteLine("\n" + new string('─', 60) + "\n");

        await AssignRolesToGroupsAsync(serviceProvider);
        Console.WriteLine("\n" + new string('─', 60) + "\n");

        await SyncAccountsAsync(serviceProvider);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n✓ Full sync completed!");
        Console.ResetColor();
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task ShowStatisticsAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n📊 Database Statistics\n");

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AccountManagementContext>();

        var groupCount = await dbContext.AccountGroupInfos.CountAsync(g => g.Active && !g.Archive);
        var accountCount = await dbContext.AccountInfos.CountAsync(a => a.Active && !a.Archive);
        var roleCount = await dbContext.AccountGroupSystemRoles
            .Where(r => r.Active && !r.Archive)
            .Select(r => r.Role)
            .Distinct()
            .CountAsync();

        Console.WriteLine($"  Account Groups: {groupCount}");
        Console.WriteLine($"  Accounts: {accountCount}");
        Console.WriteLine($"  Unique Roles: {roleCount}");

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task ClearDataMenuAsync(IServiceProvider serviceProvider)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║               ⚠️  CLEAR KEYCLOAK DATA  ⚠️               ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("WARNING: This will permanently delete data from Keycloak!");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("Select what to clear:");
        Console.WriteLine();
        Console.WriteLine("  1. Clear All Users");
        Console.WriteLine("  2. Clear All Groups");
        Console.WriteLine("  3. Clear All Realm Roles");
        Console.WriteLine("  4. Clear Everything (Users + Groups + Roles)");
        Console.WriteLine("  0. Back to main menu");
        Console.WriteLine();
        Console.Write("Enter your choice: ");

        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    await ClearUsersAsync(serviceProvider);
                    break;
                case "2":
                    await ClearGroupsAsync(serviceProvider);
                    break;
                case "3":
                    await ClearRolesAsync(serviceProvider);
                    break;
                case "4":
                    await ClearEverythingAsync(serviceProvider);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("\nInvalid choice. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nError: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            Console.ResetColor();
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    static async Task ClearUsersAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🗑️  Clearing Users from Keycloak...\n");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Are you sure? Type 'DELETE' to confirm: ");
        Console.ResetColor();

        var confirm = Console.ReadLine();
        if (confirm != "DELETE")
        {
            Console.WriteLine("Cancelled.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        using var scope = serviceProvider.CreateScope();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        var users = await keycloakService.GetAllUsersAsync();
        Console.WriteLine($"Found {users.Count} users in Keycloak\n");

        int deleted = 0, failed = 0;

        foreach (var user in users)
        {
            try
            {
                if (await keycloakService.DeleteUserAsync(user.Id!))
                {
                    deleted++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  ✓ Deleted user: {user.Username}");
                    Console.ResetColor();
                }
                else
                {
                    failed++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  ✗ Failed to delete user: {user.Username}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Error deleting user {user.Username}: {ex.Message}");
                Console.ResetColor();
            }
        }

        Console.WriteLine($"\n📊 Summary: {deleted} deleted, {failed} failed");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task ClearGroupsAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🗑️  Clearing Groups from Keycloak...\n");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Are you sure? Type 'DELETE' to confirm: ");
        Console.ResetColor();

        var confirm = Console.ReadLine();
        if (confirm != "DELETE")
        {
            Console.WriteLine("Cancelled.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        using var scope = serviceProvider.CreateScope();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        var groups = await keycloakService.GetAllGroupsAsync();
        Console.WriteLine($"Found {groups.Count} groups in Keycloak\n");

        int deleted = 0, failed = 0;

        foreach (var group in groups)
        {
            try
            {
                if (await keycloakService.DeleteGroupAsync(group.Id!))
                {
                    deleted++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  ✓ Deleted group: {group.Name}");
                    Console.ResetColor();
                }
                else
                {
                    failed++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  ✗ Failed to delete group: {group.Name}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Error deleting group {group.Name}: {ex.Message}");
                Console.ResetColor();
            }
        }

        Console.WriteLine($"\n📊 Summary: {deleted} deleted, {failed} failed");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task ClearRolesAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🗑️  Clearing Realm Roles from Keycloak...\n");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Are you sure? Type 'DELETE' to confirm: ");
        Console.ResetColor();

        var confirm = Console.ReadLine();
        if (confirm != "DELETE")
        {
            Console.WriteLine("Cancelled.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AccountManagementContext>();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        // Get roles from DB to know which ones to delete
        var dbRoles = await dbContext.AccountGroupSystemRoles
            .Where(r => r.Active && !r.Archive && !string.IsNullOrEmpty(r.Role))
            .Select(r => r.Role)
            .Distinct()
            .ToListAsync();

        Console.WriteLine($"Found {dbRoles.Count} roles in database\n");

        int deleted = 0, failed = 0, notFound = 0;

        foreach (var roleName in dbRoles)
        {
            try
            {
                var role = await keycloakService.GetRealmRoleAsync(roleName);
                if (role == null)
                {
                    notFound++;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"  ⚠ Role not found in Keycloak: {roleName}");
                    Console.ResetColor();
                    continue;
                }

                if (await keycloakService.DeleteRealmRoleAsync(roleName))
                {
                    deleted++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  ✓ Deleted role: {roleName}");
                    Console.ResetColor();
                }
                else
                {
                    failed++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  ✗ Failed to delete role: {roleName}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Error deleting role {roleName}: {ex.Message}");
                Console.ResetColor();
            }
        }

        Console.WriteLine($"\n📊 Summary: {deleted} deleted, {notFound} not found, {failed} failed");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task VerifyUserAttributesAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🔍 Verifying User Attributes in Keycloak...\n");
        Console.Write("Enter username to check (or press Enter for random user): ");
        var username = Console.ReadLine();

        using var scope = serviceProvider.CreateScope();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        if (string.IsNullOrWhiteSpace(username))
        {
            // Get first user
            var allUsers = await keycloakService.GetAllUsersAsync();
            if (!allUsers.Any())
            {
                Console.WriteLine("❌ No users found in Keycloak");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }
            username = allUsers.First().Username;
            Console.WriteLine($"Checking user: {username}");
        }

        var user = await keycloakService.GetUserByUsernameAsync(username!);
        if (user == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ User '{username}' not found in Keycloak");
            Console.ResetColor();
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"\n✓ User found: {user.Username}");
        Console.WriteLine($"  ID: {user.Id}");
        Console.WriteLine($"  Email: {user.Email}");
        Console.WriteLine($"  Enabled: {user.Enabled}");

        // Get full user details with attributes
        var userWithAttrs = await keycloakService.GetUserWithAttributesAsync(user.Id!);

        Console.WriteLine("\n📋 User Attributes:");
        if (userWithAttrs?.Attributes != null && userWithAttrs.Attributes.Any())
        {
            foreach (var attr in userWithAttrs.Attributes)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"  ✓ {attr.Key}: [{string.Join(", ", attr.Value)}]");
                Console.ResetColor();
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ⚠ No attributes found!");
            Console.ResetColor();
        }

        // Check in database
        var dbContext = scope.ServiceProvider.GetRequiredService<AccountManagementContext>();
        var dbAccount = await dbContext.AccountInfos
            .FirstOrDefaultAsync(a => a.Username == username);

        if (dbAccount != null)
        {
            Console.WriteLine($"\n📊 Database Info:");
            Console.WriteLine($"  AccountInfoId: {dbAccount.AccountInfoId}");
            Console.WriteLine($"  Username: {dbAccount.Username}");

            // Compare
            if (userWithAttrs?.Attributes != null &&
                userWithAttrs.Attributes.TryGetValue("accountInfoId", out var attrValues))
            {
                var keycloakAccountInfoId = attrValues.FirstOrDefault();
                if (keycloakAccountInfoId == dbAccount.AccountInfoId.ToString())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n✓ MATCH: Keycloak accountInfoId matches DB");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n✗ MISMATCH!");
                    Console.WriteLine($"  Keycloak: {keycloakAccountInfoId}");
                    Console.WriteLine($"  Database: {dbAccount.AccountInfoId}");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n✗ ERROR: accountInfoId attribute missing in Keycloak!");
                Console.WriteLine($"  Expected: {dbAccount.AccountInfoId}");
                Console.ResetColor();
            }
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task TestCreateUserWithAttributesAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🧪 TEST: Create User with Attributes\n");

        using var scope = serviceProvider.CreateScope();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        var testUsername = $"test_user_{DateTime.Now:yyyyMMddHHmmss}";
        var testEmail = $"{testUsername}@test.local";
        var testAccountInfoId = new Random().Next(100000, 999999);

        Console.WriteLine($"Creating test user: {testUsername}");
        Console.WriteLine($"Test AccountInfoId: {testAccountInfoId}");
        Console.WriteLine();

        var attributes = new Dictionary<string, List<string>>
        {
            { "accountInfoId", new List<string> { testAccountInfoId.ToString() } },
            { "testAttr", new List<string> { "testValue" } }
        };

        // Step 1: Create user with attributes
        Console.WriteLine("Step 1: Creating user WITH attributes in POST request...");
        var userId = await keycloakService.CreateUserAsync(
            testUsername,
            testEmail,
            "Test",
            "User",
            enabled: true,
            attributes: attributes);

        if (userId == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ Failed to create user!");
            Console.ResetColor();
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ User created with ID: {userId}");
        Console.ResetColor();

        // Step 2: Verify attributes
        Console.WriteLine("\nStep 2: Verifying attributes from Keycloak API...");
        var userWithAttrs = await keycloakService.GetUserWithAttributesAsync(userId);

        if (userWithAttrs?.Attributes != null && userWithAttrs.Attributes.Any())
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ Attributes found (from POST create):");
            foreach (var attr in userWithAttrs.Attributes)
            {
                Console.WriteLine($"  - {attr.Key}: [{string.Join(", ", attr.Value)}]");
            }
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ No attributes found after POST create!");
            Console.ResetColor();

            // Step 3: Try explicit update
            Console.WriteLine("\nStep 3: Trying explicit UPDATE attributes...");
            var updateSuccess = await keycloakService.UpdateUserAttributesAsync(userId, attributes);

            if (updateSuccess)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Update request succeeded");
                Console.ResetColor();

                // Verify again
                Console.WriteLine("\nStep 4: Verifying attributes after UPDATE...");
                var userAfterUpdate = await keycloakService.GetUserWithAttributesAsync(userId);

                if (userAfterUpdate?.Attributes != null && userAfterUpdate.Attributes.Any())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✓ Attributes found (after UPDATE):");
                    foreach (var attr in userAfterUpdate.Attributes)
                    {
                        Console.WriteLine($"  - {attr.Key}: [{string.Join(", ", attr.Value)}]");
                    }
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Still no attributes after UPDATE!");
                    Console.WriteLine("This might be a Keycloak configuration issue.");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Update request failed!");
                Console.ResetColor();
            }
        }

        // Step 5: Cleanup
        Console.WriteLine("\nStep 5: Cleanup - Delete test user? (Y/N): ");
        var cleanup = Console.ReadLine()?.ToUpperInvariant();
        if (cleanup == "Y")
        {
            await keycloakService.DeleteUserAsync(userId);
            Console.WriteLine("✓ Test user deleted");
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task EnableCustomAttributesAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🔧 ENABLE CUSTOM ATTRIBUTES (Fix for Keycloak 24+)\n");
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine();
        Console.WriteLine("⚠️  ISSUE: Keycloak 24+ has 'User Profile' feature that blocks");
        Console.WriteLine("   custom attributes by default.");
        Console.WriteLine();
        Console.WriteLine("This will enable 'Unmanaged Attributes' to allow custom attributes");
        Console.WriteLine("like 'accountInfoId' to be stored on users.");
        Console.WriteLine();
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine();

        using var scope = serviceProvider.CreateScope();
        var keycloakService = scope.ServiceProvider.GetRequiredService<KeycloakAdminService>();

        // Step 1: Get Keycloak version
        Console.WriteLine("Step 1: Checking Keycloak version...");
        var version = await keycloakService.GetKeycloakVersionAsync();
        Console.WriteLine($"  Keycloak Version: {version}");

        // Step 2: Enable unmanaged attributes
        Console.WriteLine("\nStep 2: Enabling unmanaged attributes...");
        var success = await keycloakService.EnableUnmanagedAttributesAsync(verbose: true);

        if (success)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✓ SUCCESS! Custom attributes are now enabled.");
            Console.WriteLine("\nNext steps:");
            Console.WriteLine("  1. Run Option 9 again to test");
            Console.WriteLine("  2. If test passes, run Option 2 to sync users");
            Console.WriteLine("  3. Run Option 8 to verify attributes");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠️  Could not auto-enable. Please do it manually:");
            Console.WriteLine();
            Console.WriteLine("  1. Open Keycloak Admin: http://localhost:8080");
            Console.WriteLine("  2. Login: admin / Itsvn@123");
            Console.WriteLine("  3. Select realm: servibot");
            Console.WriteLine("  4. Go to: Realm settings → User profile");
            Console.WriteLine("  5. Scroll down to 'Unmanaged Attributes'");
            Console.WriteLine("  6. Change to 'Enabled' or 'Admin can edit'");
            Console.WriteLine("  7. Click Save");
            Console.ResetColor();
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static async Task ClearEverythingAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n🗑️  Clearing ALL DATA from Keycloak...\n");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("⚠️  WARNING: This will delete ALL users, groups, and roles!");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Are you ABSOLUTELY sure? Type 'DELETE EVERYTHING' to confirm: ");
        Console.ResetColor();

        var confirm = Console.ReadLine();
        if (confirm != "DELETE EVERYTHING")
        {
            Console.WriteLine("Cancelled.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("\n📋 Clearing in order: Users → Groups → Roles\n");
        Console.WriteLine(new string('─', 60));

        await ClearUsersAsync(serviceProvider);
        Console.WriteLine("\n" + new string('─', 60));

        await ClearGroupsAsync(serviceProvider);
        Console.WriteLine("\n" + new string('─', 60));

        await ClearRolesAsync(serviceProvider);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n✓ All data cleared!");
        Console.ResetColor();
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}
