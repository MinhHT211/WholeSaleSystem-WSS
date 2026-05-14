

namespace Core.Utilities.Default
{
    public enum eDBConnection
    {
        SqlServer,
        MySQL
    }

    public class DBConnectionDefault
    {
        #region "Public functions"
        public static string GetConnectionString(
            IConfiguration configuration,
            string connectionName,
            bool isDevelopment = true)
        {
            var cnnString = configuration.GetConnectionString(connectionName);

            if (StringHelper.IsBase64String(cnnString))
            {
                var cnnStringEncrypt = StringCipher.DecryptString(cnnString);

                if ((cnnStringEncrypt == null || cnnStringEncrypt == string.Empty) && isDevelopment)
                {
                    return cnnString;
                }

                return cnnStringEncrypt == null ? string.Empty : cnnStringEncrypt;
            }

            return cnnString;
        }
        #endregion

        #region "Common system"
        public static string MigrationHistoryTable = "MigrationsHistory";
        public static string MigrationHistoryTableSchema = "Migration";
        #endregion

        #region "System management"
        public static string SystemManagement = "DB_SystemManagement";

        public static string SystemManagementHistoryTable = "SystemManagement";
        #endregion

        #region "Account management"
        public static string IdentityService = "DB_AccountManagement";

        public static string AccountManagement = "DB_AccountManagement";

        public static string AccountManagementHistoryTable = "AccountManagement";
        #endregion

        #region "Organizaion management"
        public static string OrganizationManagement = "DB_OrganizationManagement";
        #endregion
    }
}
