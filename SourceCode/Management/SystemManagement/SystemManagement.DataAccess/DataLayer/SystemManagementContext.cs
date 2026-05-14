using Common.Core.Authorization;
using Common.Core.EntityFrameworkExtensions;
using Core.Utilities.Default;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SystemManagement.Domains.Information;

namespace SystemManagement.DataAccess.DataLayer
{
    public class SystemManagementContext : BaseContext<SystemManagementContext>, IDbContextFilterTypeCache
    {
        public int FilterType { get; private set; }

        public long AccountInfoId { get; private set; }

        public long OrganizationInfoId { get; private set; }

        #region "Constructor"
        public SystemManagementContext()
        {
        }

        public SystemManagementContext(DbContextOptions<SystemManagementContext> options) : base(options)
        {
        }

        public SystemManagementContext(
            DbContextOptions<SystemManagementContext> options,
            IHttpContextAccessor httpContextAccessor) : base(options)
        {
            FilterType = 0;
            var filterTypes = new List<EnumDbContextFilterType> { EnumDbContextFilterType.Archive };

            var aIdentifierStr = TokenClaimUtils.GetClaimValue(httpContextAccessor, CustomTokenClaims.AccountInfoId);
            if (long.TryParse(aIdentifierStr, out var aIdentifier) && aIdentifier > 0)
            {
                AccountInfoId = aIdentifier;
            }

            var orgIdentifierStr = TokenClaimUtils.GetClaimValue(
                httpContextAccessor,
                CustomTokenClaims.OrganizationInfoId);
            if (long.TryParse(orgIdentifierStr, out var orgIdentifier) && orgIdentifier > 0)
            {
                OrganizationInfoId = orgIdentifier;
                filterTypes.Add(EnumDbContextFilterType.AccountGroupInfoId);
            }

            foreach (var filterType in filterTypes)
            {
                FilterType |= (int)filterType;
            }
        }
        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.ReplaceService<IModelCacheKeyFactory, DynamicModelCacheKeyFactory>(
            );

        protected void ApplyFilter(ModelBuilder modelBuilder) { FiltersExtensions.GlobalFilters(this, modelBuilder); }

        #region "Run model creating"
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Auth
            this.ConfigureSystemSchema(modelBuilder);

            // Information
            this.ConfigureInformationSchema(modelBuilder);

            ApplyFilter(modelBuilder);
        }
        #endregion

        #region "System schema"
        public DbSet<SystemInfo> SystemInfos => Set<SystemInfo>();

        public DbSet<SystemInfoExtra> SystemInfoExtras => Set<SystemInfoExtra>();

        private void ConfigureSystemSchema(ModelBuilder modelBuilder)
        {
        }

        public DbSet<VersionInfo> VersionInfos => Set<VersionInfo>();
        #endregion



        #region "Information schema"
        public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

        private void ConfigureInformationSchema(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SystemSetting>(
                entity =>
                {
                    entity.ToTable("SystemSetting", "Information");
                    entity.HasKey(e => e.SystemSettingId);
                    entity.HasIndex(e => e.ConfigKey).IsUnique();
                });
        }
        #endregion
    }
}
