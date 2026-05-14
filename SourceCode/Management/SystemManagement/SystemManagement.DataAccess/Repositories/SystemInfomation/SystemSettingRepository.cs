using Common.Core.Repositories;
using SystemManagement.DataAccess.DataLayer;
using SystemManagement.Domains.EnumModels;
using SystemManagement.Domains.Information;

namespace SystemManagement.DataAccess.Repositories.SystemInfomation
{
    public interface ISystemSettingRepository : IBaseRepository<SystemSetting, SystemManagementContext>
    {
        Task<List<SystemSetting>> GetAllSystemSettings();

        Task<SystemSetting?> GetSystemSettingByKey(eSystemConfigKey key);

        Task<List<SystemSetting>> GetSystemSettingByGroup(string configGroup);

        Task<SystemSetting> UpdateSystemSetting(SystemSetting input);
    }

    public class SystemSettingRepository : BaseRepository<SystemSetting, SystemManagementContext>, ISystemSettingRepository
    {
        public SystemSettingRepository(SystemManagementContext context) : base(context)
        {
        }

        public async Task<List<SystemSetting>> GetAllSystemSettings()
        { return await this.context.SystemSettings.AsNoTracking().ToListAsync(); }

        public async Task<SystemSetting?> GetSystemSettingByKey(eSystemConfigKey key)
        {
            return await this.context.SystemSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.ConfigKey == key.ToString());
        }

        public async Task<List<SystemSetting>> GetSystemSettingByGroup(string configGroup)
        {
            return await this.context.SystemSettings
                .AsNoTracking()
                .Where(s => s.ConfigGroup == configGroup)
                .ToListAsync();
        }

        public async Task<SystemSetting> UpdateSystemSetting(SystemSetting input)
        {
            var existing = await this.context.SystemSettings
                .FirstOrDefaultAsync(s => s.SystemSettingId == input.SystemSettingId);

            if (existing == null)
                throw new KeyNotFoundException($"SystemSetting with Id '{input.SystemSettingId}' not found.");

            existing.ConfigKey = input.ConfigKey;
            existing.ConfigValue = input.ConfigValue;
            existing.ConfigGroup = input.ConfigGroup;
            existing.Active = input.Active;
            existing.Archive = input.Archive;
            existing.Description = input.Description;

            await this.context.SaveChangesAsync();
            return existing;
        }
    }
}