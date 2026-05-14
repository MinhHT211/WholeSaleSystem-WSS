using SystemManagement.DataAccess.DataLayer;
using SystemManagement.DataAccess.Repositories.SystemInfomation;

namespace SystemManagement.DataAccess.Repositories.UnitOfWork
{
    public interface ISystemManagementUoW
    {
        #region "Commit/Rollback"
        void Commit();

        Task CommitAsync();

        void Rollback();

        Task RollbackAsync();
        #endregion

        #region "System repository"
        ISystemRepository SystemRepository { get; }
        #endregion

        #region "Information repository"
        ISystemSettingRepository SystemSettingRepository { get; }
        #endregion

        #region Version
        IVersionInfoRepository VersionInfoRepository { get; }
        #endregion
    }

    public class SystemManagementUoW : ISystemManagementUoW
    {
        #region "Constructor"
        private readonly SystemManagementContext Context;

        public SystemManagementUoW(SystemManagementContext Context) => (this.Context) = Context;
        #endregion

        #region "Commit/Rollback"
        public void Commit() { this.Context.SaveChanges(); }

        public async Task CommitAsync() { await this.Context.SaveChangesAsync(); }

        public async Task RollbackAsync() { await this.Context.DisposeAsync(); }

        public void Rollback() { this.Context.Dispose(); }
        #endregion

        #region "System repository"
        private SystemRepository? systemRepository;

        public ISystemRepository SystemRepository
        {
            get { return systemRepository = systemRepository ?? new SystemRepository(this.Context); }
        }
        #endregion

        #region "Information repository"
        private SystemSettingRepository? systemSettingRepository;

        public ISystemSettingRepository SystemSettingRepository
        {
            get
            {
                return systemSettingRepository = systemSettingRepository ?? new SystemSettingRepository(this.Context);
            }
        }

        private VersionInfoRepository? versionInfoRepository;

        public IVersionInfoRepository VersionInfoRepository
        {
            get { return versionInfoRepository = versionInfoRepository ?? new VersionInfoRepository(this.Context); }
        }
        #endregion
    }
}
