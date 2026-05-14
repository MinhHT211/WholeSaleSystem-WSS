using AccountManagement.Domains.EnumModels;
using AccountManagement.Domains.Individual;
using AccountManagement.Domains.Privilege.Role;
using AppSetting;
using Common.Core.Utilities.Identity;
using Core.EnumModels;
using Core.Utilities.Helper;
using Microsoft.EntityFrameworkCore;
using SystemManagement.Domains.EnumModels;

namespace ServiBotSystemInitialization.Seeder.Individual
{
    public static class WSSAccountGroupSeeder
    {
        public static List<AccountGroupInfo> AccountGroups()
        {
            var groups = new List<AccountGroupInfo>();
            groups.AddRange(WSSSystemAccountGroup.AccountGroups());

            return groups;
        }

        public static List<AccountGroupInfoExtra> AccountGroupInfoExtras()
        {
            var settings = new List<AccountGroupInfoExtra>();
            settings.AddRange(WSSSystemAccountGroup.AccountGroupInfoExtras());

            return settings;
        }


        public static List<AccountGroupSystemRole> AccountGroupSystemRoles()
        {
            var groupRoles = new List<AccountGroupSystemRole>();
            groupRoles.AddRange(WSSSystemAccountGroup.AccountGroupSystemRoles());

            return groupRoles;
        }


        public static void Seed(ModelBuilder modelBuilder)
        {
            // Insert info
            modelBuilder.Entity<AccountGroupInfo>().HasData(AccountGroups());

            modelBuilder.Entity<AccountGroupInfoExtra>().HasData(AccountGroupInfoExtras());

            // Insert role
            modelBuilder.Entity<AccountGroupSystemRole>().HasData(AccountGroupSystemRoles());
        }
    }

    #region "ServiBot system"
    public static class WSSSystemAccountGroup
    {
        public static List<AccountGroupInfo> AccountGroups()
        {
            var groups = new List<AccountGroupInfo>
            {
                new AccountGroupInfo
                {
                    AccountGroupInfoId = 1,
                    Code = "admin_group",
                    Name = "Nhóm quản trị hệ thống",
                    RoleId = (int)eRole.Admin,
                    OrganizationInfoId = 0,
                    CreatedAt = AppSettingConstants.InitialTime,
                    UpdatedAt = AppSettingConstants.InitialTime
                }
            };

            return groups;
        }

        public static List<AccountGroupInfoExtra> AccountGroupInfoExtras()
        {
            var settings = new List<AccountGroupInfoExtra>();

            foreach (var accountGroup in AccountGroups())
            {
                settings.Add(
                    new AccountGroupInfoExtra
                    {
                        AccountGroupInfoId = accountGroup.AccountGroupInfoId,
                        AccountGroupInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                    accountGroup.AccountGroupInfoId,
                                    (int)eAccountGroupInformationKey.SystemAccess),
                        InfoExtraKey = eAccountGroupInformationKey.SystemAccess.ToString(),
                        InfoExtraValue = ((int)eSystemIdentity.ServiBotSystem).ToString(),
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime
                    });

                settings.Add(
                    new AccountGroupInfoExtra
                    {
                        AccountGroupInfoId = accountGroup.AccountGroupInfoId,
                        AccountGroupInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                    accountGroup.AccountGroupInfoId,
                                    (int)eAccountGroupInformationKey.AdminGroup),
                        InfoExtraKey = eAccountGroupInformationKey.AdminGroup.ToString(),
                        InfoExtraValue = true.ToString(),
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime
                    });

                settings.Add(
                    new AccountGroupInfoExtra
                    {
                        AccountGroupInfoId = accountGroup.AccountGroupInfoId,
                        AccountGroupInfoExtraId =
                            IdentityGenerator.GenerateInfoExtraIdentity(
                                    accountGroup.AccountGroupInfoId,
                                    (int)eAccountGroupInformationKey.LimitFailureLoginTime),
                        InfoExtraKey = eAccountGroupInformationKey.LimitFailureLoginTime.ToString(),
                        InfoExtraValue = Int32.MaxValue.ToString(),
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime
                    });
            }
            return settings;
        }

        public static List<AccountGroupSystemRole> AccountGroupSystemRoles()
        {
            var groupRoles = new List<AccountGroupSystemRole>();


            foreach (var sysFunction in WSSSystemFunctionSeeder.SystemFunctions())
            {
                groupRoles.Add(
                    new AccountGroupSystemRole
                    {
                        AccountGroupSystemRoleId =
                            IdentityGenerator.GeneratePrivilegeIdentityByAccountGroup(
                                    1,
                                    sysFunction.SystemFunctionId,
                                    (int)ePermission.View),
                        AccountGroupInfoId = 1,
                        SystemFunctionId = sysFunction.SystemFunctionId,
                        PermissionId = (int)ePermission.View,
                        Role = StringHelper.GeneratePolicy(sysFunction.Name, ePermission.View.ToString()),
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime
                    });
                groupRoles.Add(
                    new AccountGroupSystemRole
                    {
                        AccountGroupSystemRoleId =
                            IdentityGenerator.GeneratePrivilegeIdentityByAccountGroup(
                                    1,
                                    sysFunction.SystemFunctionId,
                                    (int)ePermission.Update),
                        AccountGroupInfoId = 1,
                        SystemFunctionId = sysFunction.SystemFunctionId,
                        PermissionId = (int)ePermission.Update,
                        Role = StringHelper.GeneratePolicy(sysFunction.Name, ePermission.Update.ToString()),
                        CreatedAt = AppSettingConstants.InitialTime,
                        UpdatedAt = AppSettingConstants.InitialTime
                    });
            }
            return groupRoles;
        }
    }
    #endregion
}
