using AccountManagement.DataAccess.Utilities.RoleFactory;

namespace AccountManagement.DataAccess.Repositories.Individual
{
    public interface IAccountGroupRepository : IBaseRepository<AccountGroupInfo, AccountManagementContext>
    {
        Task<List<AccountGroupInfo>> GetAccountGroupInfos();

        Task<(AccountGroupInfo, SyncKeycloakAccountGroupInfo)> AddOrUpdateAccountGroup(AccountGroupInfo accountGroup);

        Task<(bool, SyncKeycloakAccountGroupInfo?)> RemoveAccountGroup(long accountGroupInfoId);

        Task<AccountGroupInfo?> GetAccountGroupById(long accountGroupInfoId);

        Task<AccountGroupInfo?> GetCurrentAccountGroupInfo();

        Task<AccountGroupInfo?> GetAccountGroupByCode(string code);
    }

    public class AccountGroupRepository : BaseRepository<AccountGroupInfo, AccountManagementContext>, IAccountGroupRepository
    {
        public AccountGroupRepository(AccountManagementContext context) : base(context)
        {
        }

        // GetAllAccountGroupInfo
        public async Task<List<AccountGroupInfo>> GetAccountGroupInfos()
        {
            var accountGroups = await this.context.AccountGroupInfos
                .IgnoreQueryFilters()
                .Where(a => !a.Archive)
                .Include(a => a.AccountGroupInfoExtras.Where(e => !e.Archive))
                .AsSplitQuery()
                .ToListAsync();
            return accountGroups;
        }

        // GetAccountByID
        public async Task<AccountGroupInfo?> GetAccountGroupById(long accountGroupInfoId)
        {
            var accountGroup = await this.context.AccountGroupInfos
                .Where(a => a.AccountGroupInfoId == accountGroupInfoId)
                .Include(a => a.AccountGroupInfoExtras)
                .AsSplitQuery()
                .IgnoreQueryFilters()
                .SingleOrDefaultAsync();
            return accountGroup;
        }

        // GetCurrentAccountGroupInfo
        public async Task<AccountGroupInfo?> GetCurrentAccountGroupInfo()
        {
            var accountGroup = await this.context.AccountGroupInfos
                .Where(a => a.AccountGroupInfoId == this.context.AccountGroupInfoId)
                .Include(a => a.AccountGroupInfoExtras)
                .AsSplitQuery()
                .IgnoreQueryFilters()
                .SingleOrDefaultAsync();
            return accountGroup;
        }

        // GetAccountGroupByCode
        public async Task<AccountGroupInfo?> GetAccountGroupByCode(string code)
        {
            var normalizedCode = (code ?? string.Empty).Trim();
            return await this.context.AccountGroupInfos
                .IgnoreQueryFilters()
                .Where(a => !a.Archive && a.Code == normalizedCode)
                .FirstOrDefaultAsync();
        }

        // AddOrUpdate
        public async Task<(AccountGroupInfo, SyncKeycloakAccountGroupInfo)> AddOrUpdateAccountGroup(
            AccountGroupInfo accountGroup)
        {
            var checkedAccountGroup = await this.context.AccountGroupInfos
                .Where(a => a.AccountGroupInfoId == accountGroup.AccountGroupInfoId)
                .Include(a => a.AccountGroupInfoExtras)
                .AsSplitQuery()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync();

            // Get SystemAccess from extras
            var systemAccessExtra = accountGroup.AccountGroupInfoExtras
                .FirstOrDefault(e => e.InfoExtraKey == eAccountGroupInformationKey.SystemAccess.ToString());
            var systemAccessIds = new List<int>();
            if (systemAccessExtra != null && !string.IsNullOrEmpty(systemAccessExtra.InfoExtraValue))
            {
                systemAccessIds = systemAccessExtra.InfoExtraValue
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
                    .Where(id => id > 0)
                    .ToList();
            }

            // Build SyncKeycloakAccountGroupInfo for sync to Keycloak
            var syncInfo = new SyncKeycloakAccountGroupInfo
            {
                AccountGroupInfoId = accountGroup.AccountGroupInfoId,
                GroupCode = accountGroup.Code,
                IsDeleted = accountGroup.Archive,
                SystemAccessIds = systemAccessIds
            };

            if (checkedAccountGroup == null)
            {
                // CREATE NEW ACCOUNT GROUP
                var newAccountGroup = new AccountGroupInfo
                {
                    Active = true,
                    Archive = false,

                    Code = accountGroup.Code,
                    Name = accountGroup.Name,
                    RoleId = accountGroup.RoleId,
                    OrganizationInfoId = accountGroup.OrganizationInfoId,
                };

                this.context.AccountGroupInfos.Add(newAccountGroup);
                this.context.SaveChanges();

                // Update syncInfo with new accountGroupId
                syncInfo.AccountGroupInfoId = newAccountGroup.AccountGroupInfoId;

                //Insert extras
                //Declare default extras
                var settings = CreateAccountGroupExtraInfos(newAccountGroup.AccountGroupInfoId);
                this.context.AccountGroupInfoExtras.AddRange(settings);

                foreach (var infoExtra in accountGroup.AccountGroupInfoExtras)
                {
                    if (infoExtra.InfoExtraValue != string.Empty)
                    {
                        Enum.TryParse(infoExtra.InfoExtraKey, out eAccountGroupInformationKey key);

                        infoExtra.AccountGroupInfoExtraId = IdentityGenerator.GenerateInfoExtraIdentity(
                            newAccountGroup.AccountGroupInfoId,
                            (int)key);
                        infoExtra.AccountGroupInfoId = newAccountGroup.AccountGroupInfoId;
                        infoExtra.Active = true;
                        infoExtra.Archive = false;
                        infoExtra.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                        infoExtra.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                        this.context.AccountGroupInfoExtras.Add(infoExtra);
                    }
                }

                // Add roles
                var validFunctionIds = await GetExistingSystemFunctionIdsAsync();
                var roles = RolesFactory.GetAllRoles(newAccountGroup.RoleId)?.GetRoles(newAccountGroup);
                if (roles != null)
                {
                    this.context.AccountGroupSystemRoles.AddRange(
                        roles.Where(r => validFunctionIds.Contains(r.SystemFunctionId)));
                }

                this.context.SaveChanges();

                return (newAccountGroup, syncInfo);
            }
            else
            {
                // UPDATE EXISTING ACCOUNT GROUP
                // Track removed system access for Keycloak sync
                var existingSystemAccessExtra = checkedAccountGroup.AccountGroupInfoExtras
                    .FirstOrDefault(e => e.InfoExtraKey == eAccountGroupInformationKey.SystemAccess.ToString());
                var existingSystemAccessIds = new List<int>();
                if (existingSystemAccessExtra != null && !string.IsNullOrEmpty(existingSystemAccessExtra.InfoExtraValue))
                {
                    existingSystemAccessIds = existingSystemAccessExtra.InfoExtraValue
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
                        .Where(id => id > 0)
                        .ToList();
                }

                syncInfo.RemovedSystemIds = existingSystemAccessIds.Except(systemAccessIds).ToList();
                syncInfo.SystemAccessIds = systemAccessIds;

                checkedAccountGroup.Active = accountGroup.Active;
                checkedAccountGroup.Archive = accountGroup.Archive;
                checkedAccountGroup.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);

                syncInfo.IsDeleted = checkedAccountGroup.Archive;

                if (!checkedAccountGroup.Archive)
                {
                    // Update exist account
                    checkedAccountGroup.Code = accountGroup.Code;
                    checkedAccountGroup.Name = accountGroup.Name;
                    checkedAccountGroup.OrganizationInfoId = accountGroup.OrganizationInfoId;

                    // Update role if roles change
                    if (checkedAccountGroup.RoleId != accountGroup.RoleId)
                    {
                        //Delete old roles
                        var rolesOld = this.context.AccountGroupSystemRoles
                            .Where(x => x.AccountGroupInfoId == checkedAccountGroup.AccountGroupInfoId)
                            .ToList();
                        this.context.AccountGroupSystemRoles.RemoveRange(rolesOld);

                        //Update new roles
                        checkedAccountGroup.RoleId = accountGroup.RoleId;
                        var validFunctionIds = await GetExistingSystemFunctionIdsAsync();
                        var roles = RolesFactory.GetAllRoles(checkedAccountGroup.RoleId)?.GetRoles(checkedAccountGroup);
                        if (roles != null)
                        {
                            this.context.AccountGroupSystemRoles.AddRange(
                                roles.Where(r => validFunctionIds.Contains(r.SystemFunctionId)));
                        }
                    }

                    //Update extras
                    foreach (var infoExtra in accountGroup.AccountGroupInfoExtras)
                    {
                        var checkInfoExtra = checkedAccountGroup.AccountGroupInfoExtras
                            .SingleOrDefault(
                                i => i.InfoExtraKey == infoExtra.InfoExtraKey &&
                                    i.AccountGroupInfoId == checkedAccountGroup.AccountGroupInfoId);
                        if (checkInfoExtra != null && infoExtra.InfoExtraValue != string.Empty)
                        {
                            checkInfoExtra.InfoExtraValue = infoExtra.InfoExtraValue;
                            checkInfoExtra.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                            this.context.AccountGroupInfoExtras.Update(checkInfoExtra);
                        }
                        else
                        {
                            if (infoExtra.InfoExtraValue != string.Empty)
                            {
                                Enum.TryParse(infoExtra.InfoExtraKey, out eAccountGroupInformationKey key);
                                infoExtra.AccountGroupInfoExtraId = IdentityGenerator.GenerateInfoExtraIdentity(
                                    checkedAccountGroup.AccountGroupInfoId,
                                    (int)key);
                                infoExtra.AccountGroupInfoId = checkedAccountGroup.AccountGroupInfoId;
                                infoExtra.Active = true;
                                infoExtra.Archive = false;
                                infoExtra.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                                infoExtra.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                                this.context.AccountGroupInfoExtras.Add(infoExtra);
                                this.context.SaveChanges();
                            }
                        }
                    }
                }

                this.context.AccountGroupInfos.Update(checkedAccountGroup);
                this.context.SaveChanges();

                return (checkedAccountGroup, syncInfo);
            }
        }

        public async Task<(bool, SyncKeycloakAccountGroupInfo?)> RemoveAccountGroup(long accountGroupInfoId)
        {
            var accountGroup = await this.context.AccountGroupInfos
                .Where(a => a.AccountGroupInfoId == accountGroupInfoId)
                .Include(a => a.AccountGroupInfoExtras)
                .AsSplitQuery()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync();

            if (accountGroup == null)
            {
                return (false, null);
            }

            var systemAccessExtra = accountGroup.AccountGroupInfoExtras
                .FirstOrDefault(e => e.InfoExtraKey == eAccountGroupInformationKey.SystemAccess.ToString());
            var systemAccessIds = new List<int>();
            if (systemAccessExtra != null && !string.IsNullOrEmpty(systemAccessExtra.InfoExtraValue))
            {
                systemAccessIds = systemAccessExtra.InfoExtraValue
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
                    .Where(id => id > 0)
                    .ToList();
            }

            var syncInfo = new SyncKeycloakAccountGroupInfo
            {
                AccountGroupInfoId = accountGroup.AccountGroupInfoId,
                GroupCode = accountGroup.Code,
                IsDeleted = true,
                SystemAccessIds = systemAccessIds,
            };

            var accountGroupInfoExtras = this.context.AccountGroupInfoExtras
                .IgnoreQueryFilters()
                .Where(x => x.AccountGroupInfoId == accountGroupInfoId)
                .ToList();
            var accountRelationships = this.context.AccountRelationships
                .IgnoreQueryFilters()
                .Where(x => x.AccountGroupInfoId == accountGroupInfoId)
                .ToList();
            var accountGroupSystemRoles = this.context.AccountGroupSystemRoles
                .IgnoreQueryFilters()
                .Where(x => x.AccountGroupInfoId == accountGroupInfoId)
                .ToList();

            this.context.AccountRelationships.RemoveRange(accountRelationships);
            this.context.AccountGroupSystemRoles.RemoveRange(accountGroupSystemRoles);
            this.context.AccountGroupInfoExtras.RemoveRange(accountGroupInfoExtras);
            this.context.AccountGroupInfos.Remove(accountGroup);
            this.context.SaveChanges();

            return (true, syncInfo);
        }

        private async Task<HashSet<long>> GetExistingSystemFunctionIdsAsync()
        {
            var ids = await this.context.SystemFunctions
                .IgnoreQueryFilters()
                .Select(f => f.SystemFunctionId)
                .ToListAsync();

            return [.. ids];
        }

        private List<AccountGroupInfoExtra> CreateAccountGroupExtraInfos(long accountGroupId)
        {
            var settings = new List<AccountGroupInfoExtra>();

            settings.Add(
                new AccountGroupInfoExtra
                {
                    AccountGroupInfoId = accountGroupId,
                    AccountGroupInfoExtraId =
                        IdentityGenerator.GenerateInfoExtraIdentity(
                                accountGroupId,
                                (int)eAccountGroupInformationKey.LimitFailureLoginTime),
                    InfoExtraKey = eAccountGroupInformationKey.LimitFailureLoginTime.ToString(),
                    InfoExtraValue = Int32.MaxValue.ToString(),
                });
            return settings;
        }
    }
}

