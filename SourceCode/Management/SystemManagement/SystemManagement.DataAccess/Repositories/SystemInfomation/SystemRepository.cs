using Common.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using SystemManagement.DataAccess.DataLayer;
using SystemManagement.Domains.Information;

namespace SystemManagement.DataAccess.Repositories.SystemInfomation
{
    public interface ISystemRepository : IBaseRepository<SystemInfo, SystemManagementContext>
    {
        Task<SystemInfo?> GetSystemInfoBySystemId(long systemId);

        Task<ConcurrentDictionary<long, SystemInfo>> GetSystemInfos();

    }

    public class SystemRepository : BaseRepository<SystemInfo, SystemManagementContext>, ISystemRepository
    {
        public SystemRepository(SystemManagementContext context) : base(context)
        {
        }

        public async Task<SystemInfo?> GetSystemInfoBySystemId(long systemId)
        {
            var system = await this.context.SystemInfos
                .Where(t => t.SystemInfoId == systemId)
                .Include(t => t.SystemInfoExtras)
                .FirstOrDefaultAsync();

            return system;
        }

        public async Task<ConcurrentDictionary<long, SystemInfo>> GetSystemInfos()
        {
            var systemsDict = new ConcurrentDictionary<long, SystemInfo>();

            var systems = await this.context.SystemInfos.Include(t => t.SystemInfoExtras).ToListAsync();
            foreach (var system in systems)
            {
                systemsDict.TryAdd(system.SystemInfoId, system);
            }

            return systemsDict;
        }
    }
}
