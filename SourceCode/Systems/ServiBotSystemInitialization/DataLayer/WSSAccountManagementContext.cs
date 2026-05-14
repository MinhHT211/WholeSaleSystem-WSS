using AccountManagement.DataAccess.DataLayer;
using Core.Utilities.Default;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiBotSystemInitialization.DataLayer
{
    public class WSSAccountManagementContext : AccountManagementContext
    {
        public WSSAccountManagementContext()
        {
        }

        public WSSAccountManagementContext(DbContextOptions<AccountManagementContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = ContextConfigurationHelper.BuildConfiguration();
                var connectionString = configuration.GetConnectionString(DBConnectionDefault.AccountManagement);

                optionsBuilder.UseSqlServer(
                    connectionString,
                    options =>
                    {
                        options.MigrationsHistoryTable(
                            DBConnectionDefault.MigrationHistoryTable,
                            DBConnectionDefault.MigrationHistoryTableSchema);
                        options.CommandTimeout((int)TimeSpan.FromMinutes(10).TotalSeconds);

                        options.UseNetTopologySuite();
                    });
            }

            optionsBuilder.EnableSensitiveDataLogging();
        }

        #region "Run model creating"
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Functions
            WSSSystemFunctionSeeder.Seed(modelBuilder);
            WSSPermissionSeeder.Seed(modelBuilder);

            WSSAccountGroupSeeder.Seed(modelBuilder);
            WSSAccountInfoSeeder.Seed(modelBuilder);
        }
        #endregion
    }
}
