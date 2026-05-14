using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Common.Core.DataLayer
{
    public class BaseContext<TContext> : DbContext where TContext : DbContext
    {
        static BaseContext()
        {
        }

        protected BaseContext() : base()
        {
        }

        protected BaseContext(DbContextOptions options) : base(options)
        {
        }

        /// <summary>
        /// Normalizes all DateTime properties on tracked entities to DateTimeKind.Unspecified before saving.
        /// This ensures consistent JSON serialization (no 'Z' suffix) regardless of whether the entity
        /// was newly created (DateTimeKind.Utc from constructor) or read from DB (DateTimeKind.Unspecified).
        /// </summary>
        public override int SaveChanges()
        {
            NormalizeDateTimeKinds();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            NormalizeDateTimeKinds();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void NormalizeDateTimeKinds()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                {
                    foreach (var property in entry.Properties)
                    {
                        if (property.CurrentValue is DateTime dt && dt.Kind == DateTimeKind.Utc)
                        {
                            property.CurrentValue = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                        }
                    }
                }
            }
        }
    }
}
