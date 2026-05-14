using AccountManagement.Domains.Auth;
using AccountManagement.Domains.History;
using AccountManagement.Domains.Individual;
using AccountManagement.Domains.Privilege.Function;
using AccountManagement.Domains.Privilege.Role;
using Common.Core.Authorization;
using Common.Core.DataLayer;
using Common.Core.EntityFrameworkExtensions;
using Core.Utilities.Default;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace AccountManagement.DataAccess.DataLayer
{
    public class AccountManagementContext : BaseContext<AccountManagementContext>, IDbContextFilterTypeCache
    {
        public int FilterType { get; private set; }

        public long AccountInfoId { get; private set; }

        public long AccountGroupInfoId { get; private set; }

        #region "Constructor"
        public AccountManagementContext()
        {
        }

        public AccountManagementContext(DbContextOptions<AccountManagementContext> options) : base(options)
        {
        }

        public AccountManagementContext(
            DbContextOptions<AccountManagementContext> options,
            IHttpContextAccessor httpContextAccessor) : base(options)
        {
            FilterType = 0;
            var filterTypes = new List<EnumDbContextFilterType> { EnumDbContextFilterType.Archive };

            var aIdentifierStr = TokenClaimUtils.GetClaimValue(httpContextAccessor, CustomTokenClaims.AccountInfoId);
            if (long.TryParse(aIdentifierStr, out var aIdentifier) && aIdentifier > 0)
            {
                AccountInfoId = aIdentifier;
            }

            var agIdentifierStr = TokenClaimUtils.GetClaimValue(httpContextAccessor, CustomTokenClaims.AccountGroupInfoId);
            if (long.TryParse(agIdentifierStr, out var agIdentifier) && agIdentifier > 0)
            {
                AccountGroupInfoId = agIdentifier;
            }

            var orgIdentifierStr = TokenClaimUtils.GetClaimValue(
                httpContextAccessor,
                CustomTokenClaims.AccountGroupInfoId);
            if (long.TryParse(orgIdentifierStr, out var orgIdentifier) && orgIdentifier > 0)
            {
                AccountGroupInfoId = orgIdentifier;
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
            this.ConfigureAuthSchema(modelBuilder);

            // Individual
            this.ConfigureIndividualSchema(modelBuilder);

            // History
            this.ConfigureHistorySchema(modelBuilder);

            // Privilege
            this.ConfigurePrivilegeSchema(modelBuilder);

            ApplyFilter(modelBuilder);
        }
        #endregion

        #region "Auth schema"
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        public DbSet<PasswordToken> PasswordTokens => Set<PasswordToken>();

        public DbSet<VerificationCode> VerificationCodes => Set<VerificationCode>();


        private void ConfigureAuthSchema(ModelBuilder modelBuilder)
        {
        }
        #endregion

        #region "Individual schema"
        public DbSet<AccountGroupInfo> AccountGroupInfos => Set<AccountGroupInfo>();

        public DbSet<AccountGroupInfoExtra> AccountGroupInfoExtras => Set<AccountGroupInfoExtra>();

        public DbSet<AccountInfo> AccountInfos => Set<AccountInfo>();

        public DbSet<AccountInfoExtra> AccountInfoExtras => Set<AccountInfoExtra>();

        public DbSet<AccountRelationship> AccountRelationships => Set<AccountRelationship>();

        private void ConfigureIndividualSchema(ModelBuilder modelBuilder)
        {
            #region "Configure indexes for individual schema"
            modelBuilder.Entity<AccountGroupInfo>()
                .HasIndex(a => a.Code)
                .HasDatabaseName("IDX_AccountGroupInfo_AccountGroupInfoId");

            modelBuilder.Entity<AccountGroupInfoExtra>()
                .HasIndex(a => a.InfoExtraKey)
                .HasDatabaseName("IDX_AccountGroupInfoExtra_InfoExtraKey");

            modelBuilder.Entity<AccountInfo>()
                .HasIndex(a => a.AccountGUID)
                .IsUnique()
                .HasDatabaseName("IDX_AccountInfo_AccountGUID");

            modelBuilder.Entity<AccountInfoExtra>()
                .HasIndex(a => a.InfoExtraKey)
                .HasDatabaseName("IDX_AccountInfoExtra_InfoExtraKey");
            #endregion
        }
        #endregion

        #region "Historical schema"
        public DbSet<AccountActivityHistory> AccountActivityHistories => Set<AccountActivityHistory>();


        private void ConfigureHistorySchema(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccountActivityHistory>()
                .HasIndex(a => a.CreatedAt)
                .HasDatabaseName("IDX_AccountActivityHistory_CreatedAt");
        }
        #endregion

        #region "Privilege schema"
        public DbSet<SystemGroupFunction> SystemGroupFunctions => Set<SystemGroupFunction>();

        public DbSet<SystemFunction> SystemFunctions => Set<SystemFunction>();

        public DbSet<Permission> Permissions => Set<Permission>();

        public DbSet<AccountGroupSystemRole> AccountGroupSystemRoles => Set<AccountGroupSystemRole>();

        public DbSet<AccountSystemRole> AccountSystemRoles => Set<AccountSystemRole>();

        private void ConfigurePrivilegeSchema(ModelBuilder modelBuilder)
        {
        }
        #endregion
    }
}
