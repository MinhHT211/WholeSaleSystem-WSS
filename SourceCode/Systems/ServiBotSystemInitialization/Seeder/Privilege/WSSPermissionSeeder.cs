using AccountManagement.Domains.Privilege.Function;
using Core.EnumModels;
using Microsoft.EntityFrameworkCore;

namespace ServiBotSystemInitialization.Seeder.Privilege
{
    public static class WSSPermissionSeeder
    {
        public static List<Permission> Permissions()
        {
            var permissions = new List<Permission>
            {
                new Permission(ePermission.View),
                new Permission(ePermission.Update),
            };

            return permissions;
        }

        public static void Seed(ModelBuilder modelBuilder) { modelBuilder.Entity<Permission>().HasData(Permissions()); }
    }
}
