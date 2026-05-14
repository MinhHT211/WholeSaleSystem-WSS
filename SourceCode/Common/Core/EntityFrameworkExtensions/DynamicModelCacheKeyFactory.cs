namespace Common.Core.EntityFrameworkExtensions
{
    public interface IDbContextFilterTypeCache
    {
        int FilterType { get; }
    }

    public class DynamicModelCacheKeyFactory : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime)
        {
            if (context is IDbContextFilterTypeCache dynamicContext)
            {
                return (context.GetType(), dynamicContext.FilterType);
            }
            return context.GetType();
        }
    }
}
