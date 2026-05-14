namespace AccountManagement.DataAccess.Utilities.RoleFactory
{
    public class OperatorRoles : BaseRoles
    {
        public static List<int> Functions()
        {
            return Enum.GetValues<eSystemFunction>()
                       .Where(f => f != eSystemFunction.AccountGroupManagement
                                && f != eSystemFunction.AccountManagement
                                && f != eSystemFunction.OrganizationManagement)
                       .Select(f => (int)f)
                       .ToList();
        }

        public override List<AccountGroupSystemRole> GetRoles(AccountGroupInfo group)
        {
            var roles = new List<AccountGroupSystemRole>();
            foreach (var function in Functions())
            {
                roles.Add(
                    new AccountGroupSystemRole
                    {
                        AccountGroupSystemRoleId =
                            IdentityGenerator.GeneratePrivilegeIdentityByAccountGroup(
                                    group.AccountGroupInfoId,
                                    function,
                                    (int)ePermission.View),
                        AccountGroupInfoId = group.AccountGroupInfoId,
                        SystemFunctionId = function,
                        PermissionId = (int)ePermission.View,
                        Role =
                            StringHelper.GeneratePolicy(
                                    ((eSystemFunction)function).ToString(),
                                    ePermission.View.ToString()),
                    });
                roles.Add(
                    new AccountGroupSystemRole
                    {
                        AccountGroupSystemRoleId =
                            IdentityGenerator.GeneratePrivilegeIdentityByAccountGroup(
                                    group.AccountGroupInfoId,
                                    function,
                                    (int)ePermission.Update),
                        AccountGroupInfoId = group.AccountGroupInfoId,
                        SystemFunctionId = function,
                        PermissionId = (int)ePermission.Update,
                        Role =
                            StringHelper.GeneratePolicy(
                                    ((eSystemFunction)function).ToString(),
                                    ePermission.Update.ToString()),
                    });
            }

            return roles;
        }
    }
}
