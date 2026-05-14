namespace Core.Extensions
{
    public static class DatabaseExtension
    {
        public static DbContextOptionsBuilder AddCustomDBContext(
            this DbContextOptionsBuilder optionsBuilder,
            IConfiguration configuration,
            string connectionName,
            bool isDevelopment)
        {
            var provider = configuration.GetValue("Provider", AppSettingConstants.DBProviderName);
            switch (provider)
            {
                case "SqlServer":
                    optionsBuilder.UseSqlServer(
                        DBConnectionDefault.GetConnectionString(configuration, connectionName, isDevelopment),
                        options =>
                        {
                            options.MigrationsHistoryTable(
                                DBConnectionDefault.MigrationHistoryTable,
                                DBConnectionDefault.MigrationHistoryTableSchema);

                            options.CommandTimeout((int)TimeSpan.FromMinutes(10).TotalSeconds);
                        })
                        .EnableSensitiveDataLogging();

                    break;

                // case "MySql":
                //     optionsBuilder.UseMySql(
                //         DBConnectionDefault.GetConnectionString(configuration, connectionName, isDevelopment),
                //         new MySqlServerVersion(new Version(8, 0, 26)),
                //         options =>
                //         {
                //             options.SchemaBehavior(MySqlSchemaBehavior.Ignore);
                //             options.SchemaBehavior(
                //                 MySqlSchemaBehavior.Translate,
                //                 (schema, table) => $"{schema}_{table}");
                //             options.EnableRetryOnFailure();
                //         });
                //     break;

                default:
                    throw new Exception($"Unsupported provider: {provider}");
            }

            return optionsBuilder;
        }

        public static DbContextOptionsBuilder AddCustomDBContext(
            this DbContextOptionsBuilder optionsBuilder,
            string provider,
            string cnnString,
            bool isDevelopment)
        {
            switch (provider)
            {
                case "SqlServer":
                    optionsBuilder.UseSqlServer(
                        cnnString,
                        options =>
                        {
                            options.MigrationsHistoryTable(
                                DBConnectionDefault.MigrationHistoryTable,
                                DBConnectionDefault.MigrationHistoryTableSchema);

                            options.CommandTimeout((int)TimeSpan.FromMinutes(10).TotalSeconds);

                            options.UseNetTopologySuite();
                        })
                        .EnableSensitiveDataLogging()
                        .ConfigureWarnings(b => b.Ignore(SqlServerEventId.SavepointsDisabledBecauseOfMARS));

                    break;

                // case "MySql":
                //     optionsBuilder.UseMySql(
                //         cnnString,
                //         new MySqlServerVersion(new Version(8, 0, 26)),
                //         options =>
                //         {
                //             options.SchemaBehavior(MySqlSchemaBehavior.Ignore);
                //             options.SchemaBehavior(
                //                 MySqlSchemaBehavior.Translate,
                //                 (schema, table) => $"{schema}_{table}");
                //             options.EnableRetryOnFailure();
                //         });
                //     break;

                default:
                    throw new Exception($"Unsupported provider: {provider}");
            }

            return optionsBuilder;
        }
    }
}
