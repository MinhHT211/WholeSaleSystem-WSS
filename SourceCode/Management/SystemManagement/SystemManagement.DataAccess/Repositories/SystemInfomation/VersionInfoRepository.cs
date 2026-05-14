using Common.Core.Repositories;
using SystemManagement.DataAccess.DataLayer;
using SystemManagement.Domains.Information;

namespace SystemManagement.DataAccess.Repositories.SystemInfomation
{
    public interface IVersionInfoRepository : IBaseRepository<VersionInfo, SystemManagementContext>
    {
        Task<List<VersionInfo>> GetAllVersionInfos();

        Task<VersionInfo?> GetVersionInfoById(long versionInfoId);

        Task<VersionInfo> AddVersionInfo(VersionInfo input);

        Task<VersionInfo> UpdateVersionInfo(VersionInfo input);
    }

    public class VersionInfoRepository : BaseRepository<VersionInfo, SystemManagementContext>, IVersionInfoRepository
    {
        public VersionInfoRepository(SystemManagementContext context) : base(context)
        {
        }

        public async Task<List<VersionInfo>> GetAllVersionInfos()
        {
            return await this.context.VersionInfos
                .AsNoTracking()
                .OrderBy(v => v.Major)
                .ThenBy(v => v.Minor)
                .ThenBy(v => v.Patch)
                .ToListAsync();
        }

        public async Task<VersionInfo?> GetVersionInfoById(long versionInfoId)
        {
            return await this.context.VersionInfos
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.VersionInfoId == versionInfoId);
        }

        public async Task<VersionInfo> AddVersionInfo(VersionInfo input)
        {
            input.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
            input.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
            await this.context.VersionInfos.AddAsync(input);
            await this.context.SaveChangesAsync();
            return input;
        }

        public async Task<VersionInfo> UpdateVersionInfo(VersionInfo input)
        {
            var existing = await this.context.VersionInfos
                .FirstOrDefaultAsync(v => v.VersionInfoId == input.VersionInfoId);

            if (existing == null)
                throw new KeyNotFoundException($"VersionInfo with Id '{input.VersionInfoId}' not found.");

            existing.Major = input.Major;
            existing.Minor = input.Minor;
            existing.Patch = input.Patch;
            existing.ReleaseNote = input.ReleaseNote;
            existing.ReleaseDate = input.ReleaseDate;
            existing.Active = input.Active;
            existing.Archive = input.Archive;
            existing.UpdatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);

            await this.context.SaveChangesAsync();
            return existing;
        }
    }
}