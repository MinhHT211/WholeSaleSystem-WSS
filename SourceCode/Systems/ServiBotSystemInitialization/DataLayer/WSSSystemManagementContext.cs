using Core.Utilities.Default;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SystemManagement.DataAccess.DataLayer;

namespace ServiBotSystemInitialization.DataLayer
{
    public class WSSSystemManagementContext : SystemManagementContext
    {
        public WSSSystemManagementContext()
        {
        }

        public WSSSystemManagementContext(DbContextOptions<SystemManagementContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = ContextConfigurationHelper.BuildConfiguration();
                var connectionString = configuration.GetConnectionString(DBConnectionDefault.SystemManagement);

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

            WSSSystemInfoSeeder.Seed(modelBuilder);
            WSSSystemSettingSeeder.Seed(modelBuilder);
        }
        #endregion
    }
}
