using AccountManagement.DataAccess.DataLayer;
using AccountManagement.Domains.EnumModels;
using AccountManagement.Domains.Privilege.Function;
using AccountManagement.Domains.Privilege.Role;
using Common.Core.Repositories;
using Core.EnumModels;
using Core.Utilities.Helper;
using Microsoft.EntityFrameworkCore;

namespace AccountManagement.DataAccess.Repositories.Privilege
{
    public interface IPrivilegeRepository : IBaseRepository<SystemGroupFunction, AccountManagementContext>
    {
        Task<List<SystemGroupFunction>> GetSystemGroupFunctions(List<AccountGroupSystemRole> systemRoles);

        Task<List<SystemGroupFunction>> GetSystemGroupFunctions(long systemId, bool isAdmin);

        Task<List<AccountGroupSystemRole>> GetAccountGroupSystemRolesByAccountId(long accountId);

        Task<List<AccountGroupSystemRole>> GetAccountGroupSystemRolesByAccountGroupId(long accountGroupId);

        Task<List<AccountGroupSystemRole>> GetSystemRolesBySystemId(long systemId);

        Task<bool> UpdateAccountGroupSystemRoles(
            int systemId,
            long accountGroupId,
            List<AccountGroupSystemRole> systemRolesDB);
    }

    public class PrivilegeRepository : BaseRepository<SystemGroupFunction, AccountManagementContext>, IPrivilegeRepository
    {
        public PrivilegeRepository(AccountManagementContext context) : base(context)
        {
        }

        public async Task<List<SystemGroupFunction>> GetSystemGroupFunctions(List<AccountGroupSystemRole> systemRoles)
        {
            var systemRoleFunctionIds = systemRoles.Select(r => r.SystemFunctionId).Distinct().ToList();
            var groupFunctions = await this.context.SystemGroupFunctions
                .Include(a => a.SystemFunctions)
                .Where(g => g.SystemFunctions.Any((f) => systemRoleFunctionIds.Contains(f.SystemFunctionId)))
                .AsNoTracking()
                .ToListAsync();

            foreach (var groupFunction in groupFunctions)
            {
                groupFunction.SystemFunctions = groupFunction.SystemFunctions
                    .Where(f => systemRoleFunctionIds.Contains(f.SystemFunctionId))
                    .ToList();
            }

            return groupFunctions;
        }

        public async Task<List<SystemGroupFunction>> GetSystemGroupFunctions(long systemId, bool isAdmin)
        { return await this.context.SystemGroupFunctions.Include(a => a.SystemFunctions).ToListAsync(); }

        public async Task<List<AccountGroupSystemRole>> GetAccountGroupSystemRolesByAccountId(long accountId)
        {
            var roles = new List<AccountGroupSystemRole>();

            // Get relationship by account group info taken above
            var relationships = await this.context.AccountRelationships
                .Where(r => r.AccountInfoId == accountId && r.Active)
                .ToListAsync();

            if (relationships.Count() == 0)
            {
                return roles;
            }

            var accountGroupIds = relationships.Select(a => a.AccountGroupInfoId).ToList();

            // Get account group info by list
            var accountGroups = await this.context.AccountGroupInfos
                .IgnoreQueryFilters()
                .Include(a => a.AccountGroupSystemRoles)
                .Where(a => accountGroupIds.Contains(a.AccountGroupInfoId) && a.Active && !a.Archive)
                .ToListAsync();

            foreach (var accountGroup in accountGroups)
            {
                foreach (var role in accountGroup.AccountGroupSystemRoles)
                {
                    roles.Add(role);
                }
            }

            return roles;
        }

        public async Task<List<AccountGroupSystemRole>> GetAccountGroupSystemRolesByAccountGroupId(long accountGroupId)
        {
            var roles = new List<AccountGroupSystemRole>();

            // Get account group info by list
            var accountGroup = await this.context.AccountGroupInfos
                .Include(a => a.AccountGroupSystemRoles)
                .Where(a => a.AccountGroupInfoId == accountGroupId && a.Active && !a.Archive)
                .FirstOrDefaultAsync();

            if (accountGroup != null)
            {
                foreach (var role in accountGroup.AccountGroupSystemRoles)
                {
                    roles.Add(role);
                }
            }

            return roles;
        }


        public async Task<bool> UpdateAccountGroupSystemRoles(
            int systemId,
            long accountGroupId,
            List<AccountGroupSystemRole> systemRolesDB)
        {
            // Get list group ids
            var accesses = await this.context.AccountGroupInfoExtras
                .Where(
                    i => i.InfoExtraKey == eAccountGroupInformationKey.SystemAccess.ToString() &&
                        i.InfoExtraValue == systemId.ToString() &&
                        i.Active)
                .ToListAsync();

            if (accesses.Count() == 0)
            {
                return false;
            }
            var accountGroupIds = accesses.Select(r => r.AccountGroupInfoId).ToList();

            // Get account group by account group id
            var accountGroup = await this.context.AccountGroupInfos
                .Include(a => a.AccountGroupInfoExtras)
                .Where(a => a.AccountGroupInfoId == accountGroupId && a.Active && !a.Archive)
                .FirstOrDefaultAsync();

            var existRoles = this.context.AccountGroupSystemRoles
                .Where(sr => sr.AccountGroupInfoId == accountGroupId && sr.Active)
                .ToList();

            this.context.AccountGroupSystemRoles.RemoveRange(existRoles);

            foreach (var role in systemRolesDB)
            {
                role.AccountGroupInfoId = accountGroupId;

                // Get system
                string systemFunctionIdStr = ((eSystemFunction)role.SystemFunctionId).ToString();
                string permissionIdStr = ((ePermission)role.PermissionId).ToString();

                role.Role = StringHelper.GeneratePolicy(systemFunctionIdStr, permissionIdStr);
            }
            context.AccountGroupSystemRoles.AddRange(systemRolesDB);
            this.context.SaveChanges();

            return true;
        }

        public async Task<List<AccountGroupSystemRole>> GetSystemRolesBySystemId(long systemId)
        {
            var roles = new List<AccountGroupSystemRole>();
            var accountGroups = await this.context.AccountGroupInfos
                .Where(a => a.Active && !a.Archive)
                .Include(a => a.AccountGroupInfoExtras)
                .ToListAsync();

            foreach (var group in accountGroups)
            {
                if (group.GetInformationValueOrDefaultByKey(eAccountGroupInformationKey.SystemAccess) ==
                    systemId.ToString() &&
                    group.GetInformationValueOrDefaultByKey(eAccountGroupInformationKey.AdminGroup).ToUpper() ==
                    true.ToString().ToUpper())
                {
                    roles = await this.GetAccountGroupSystemRolesByAccountGroupId(group.AccountGroupInfoId);
                }
            }

            return roles;
        }
    }
}
