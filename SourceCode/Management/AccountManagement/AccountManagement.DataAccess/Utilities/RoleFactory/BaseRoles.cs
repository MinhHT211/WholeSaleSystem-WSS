namespace AccountManagement.DataAccess.Utilities.RoleFactory
{
    public abstract class BaseRoles
    {
        public abstract List<AccountGroupSystemRole> GetRoles(AccountGroupInfo group);
    }

    public static class RolesFactory
    {
        public static BaseRoles? GetAllRoles(int roleId)
        {
            switch (roleId)
            {
                case (int)eRole.Admin:
                    return new AdminRoles();
                case (int)eRole.Operator:
                    return new OperatorRoles();
            }

            return null;
        }
    }
}
