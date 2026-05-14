namespace Common.Core.Repositories
{
    public interface IBaseRepository<T, TContext> where T : BaseModel where TContext : DbContext
    {
        IEnumerable<T> GetAll();

        List<T> BulkRead(List<T> entitiesToFilter);

        T? GetByID(object id);

        IEnumerable<T> Get(
            Expression<Func<T, bool>>? filter = default,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = default,
            string includeProperties = "");

        IEnumerable<T> GetWithRawSql(string query, params object[] parameters);

        void Insert(T entity);

        void InsertRange(List<T> entitiesToInsert);

        void BulkInsertRange(ILogger logger,
            List<T> entitiesToInsert,
            bool includeGraph = false,
            bool outputIdentity = false,
            int maxRetries = 3,
            int retryDelaySeconds = 2);

        void Update(T entityToUpdate);

        void UpdateRange(List<T> entitiesToUpdate);

        void BulkUpdateRange(List<T> entitiesToUpdate, bool includeGraph = false, bool outputIdentity = false);

        void BulkInsertOrUpdateRange(List<T> entitiesToUpdate, bool includeGraph = false, bool outputIdentity = false);

        void Delete(T entityToDelete);

        void DeleteRange(List<T> entitiesToDelete);

        void Delete(object id);
    }

    public class BaseRepository<T, TContext> : IBaseRepository<T, TContext> where T : BaseModel
        where TContext : DbContext
    {
        protected readonly TContext context;
        protected DbSet<T> entities;
        protected int batchSize = 10000;

        public BaseRepository(TContext context)
        {
            this.context = context;
            entities = context.Set<T>();
        }

        public void SetBatchSize(int batchSize) { this.batchSize = batchSize; }

        public IEnumerable<T> GetAll() { return entities.Where(e => e.Archive == false).AsEnumerable(); }

        public List<T> BulkRead(List<T> entitiesToFilter)
        {
            context.BulkRead(entitiesToFilter);

            return entitiesToFilter.ToList();
        }

        public virtual T? GetByID(object id) { return entities.Find(id); }

        public virtual IEnumerable<T> Get(
            Expression<Func<T, bool>>? filter = default,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = default,
            string includeProperties = "")
        {
            IQueryable<T> query = entities;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties.Split(
                    new char[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }


            if (orderBy != null)
            {
                return orderBy(query).ToList();
            }
            else
            {
                return query.ToList();
            }
        }

        public virtual IEnumerable<T> GetWithRawSql(string query, params object[] parameters)
        { return entities.FromSqlRaw(query, parameters).ToList(); }

        public virtual void Insert(T entity) { entities.Add(entity); }

        public virtual void InsertRange(List<T> entitiesToInsert) { entities.AddRange(entitiesToInsert); }

        public virtual void BulkInsertRange(
            ILogger logger,
            List<T> entitiesToInsert,
            bool includeGraph = false,
            bool outputIdentity = false,
            int maxRetries = 3,
            int retryDelaySeconds = 2)
        {
            var bulkConfig = new BulkConfig
            {
                SetOutputIdentity = outputIdentity,
                BatchSize = this.batchSize,
                IncludeGraph = includeGraph
            };

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    using (var transaction = context.Database.BeginTransaction())
                    {
                        context.BulkInsert(entitiesToInsert, bulkConfig);
                        transaction.Commit();
                    }
                    break; // Exit the loop if successful
                }
                catch (Exception ex)
                {
                    logger.LogWarning(
                        ex,
                        "Bulk insert attempt {AttemptNumber} failed. Exception: {ExceptionMessage}",
                        attempt,
                        ex.Message);

                    if (attempt == maxRetries)
                    {
                        logger.LogError(
                            ex,
                            "Bulk insert failed after {MaxRetries} attempts. Aborting operation.",
                            maxRetries);
                        throw;
                    }
                    else
                    {
                        logger.LogInformation(
                            "Retrying bulk insert in {RetryDelaySeconds} seconds... (Attempt {NextAttemptNumber} of {MaxRetries})",
                            retryDelaySeconds,
                            attempt + 1,
                            maxRetries);
                        Thread.Sleep(TimeSpan.FromSeconds(retryDelaySeconds));
                    }
                }
            }
        }

        public virtual void Update(T entityToUpdate) { entities.Update(entityToUpdate); }

        public virtual void UpdateRange(List<T> entitiesToUpdate) { entities.UpdateRange(entitiesToUpdate); }

        public virtual void BulkUpdateRange(
            List<T> entitiesToUpdate,
            bool includeGraph = false,
            bool outputIdentity = false)
        {
            using (var transaction = context.Database.BeginTransaction())
            {
                var bulkConfig = new BulkConfig
                {
                    SetOutputIdentity = outputIdentity,
                    BatchSize = this.batchSize,
                    IncludeGraph = includeGraph
                };
                context.BulkUpdate(entitiesToUpdate, bulkConfig);
                transaction.Commit();
            }
        }

        public virtual void BulkInsertOrUpdateRange(
            List<T> entitiesToUpdate,
            bool includeGraph = false,
            bool outputIdentity = false)
        {
            using (var transaction = context.Database.BeginTransaction())
            {
                var bulkConfig = new BulkConfig
                {
                    SetOutputIdentity = outputIdentity,
                    BatchSize = this.batchSize,
                    IncludeGraph = includeGraph
                };
                context.BulkInsertOrUpdate(entitiesToUpdate, bulkConfig);
                transaction.Commit();
            }
        }

        public virtual void Delete(object id)
        {
            var entityToDelete = entities.Find(id);
            if (entityToDelete != null)
            {
                Delete(entityToDelete);
            }
        }

        public virtual void DeleteRange(List<T> entitiesToDelete) { entities.RemoveRange(entitiesToDelete); }

        public virtual void Delete(T entityToDelete)
        {
            if (context.Entry(entityToDelete).State == EntityState.Detached)
            {
                entities.Attach(entityToDelete);
            }
            entities.Remove(entityToDelete);
        }
    }
}
