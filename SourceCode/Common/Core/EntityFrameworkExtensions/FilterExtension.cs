using System;
using System.Collections.Generic;
using System.Text;
//-----------------------------------------------------------------------
// <copyright file="FiltersExtensions.cs" company="Vietnam Informatics Technology Solution Joint Stock Company">
//     Namespace : Common.Core.EntityFrameworkExtensions
//     Class     : FiltersExtensions
//     Author    : Tung Duong
//     Date      : 20/03/2026 16:14:38
//     Copyright (c) Vietnam Informatics Technology Solution Joint Stock Company. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Common.Core.EntityFrameworkExtensions
{
    public class FilterExtension
    {
        private Type _type;
        private readonly List<Expression> _expressions;
        private readonly ParameterExpression _tableParam;
        public FilterExtension(Type type)
        {
            _type = type;
            _tableParam = Expression.Parameter(type, "x");
            _expressions = new List<Expression>();
        }

        public FilterExtension AddFilter(string field, Expression value)
        {
            var prop = Expression.Property(_tableParam, field);
            var convertedValue = prop.Type != value.Type
                ? Expression.Convert(value, prop.Type)
                : value;
            _expressions.Add(Expression.Equal(prop, convertedValue));
            return this;
        }

        public FilterExtension AddFilterListContains<T>(string field, Expression values)
        {
            var methodInfo = typeof(List<T>).GetMethod("Contains", new Type[] { typeof(T) });
            var prop = Expression.Property(_tableParam, field);
            _expressions.Add(Expression.Call(values, methodInfo, prop));
            return this;
        }

        public Expression GetFilter(string field, Expression value)
        {
            var prop = Expression.Property(_tableParam, field);
            var convertedValue = prop.Type != value.Type
                ? Expression.Convert(value, prop.Type)
                : value;
            return Expression.Equal(prop, convertedValue);
        }

        public Expression GetFilterListContains<T>(string field, Expression values)
        {
            var methodInfo = typeof(List<T>).GetMethod("Contains", new Type[] { typeof(T) });

            Expression prop = Expression.Convert(
                            Expression.Property(_tableParam, field),
                            typeof(T)
                        );

            return Expression.Call(values, method: methodInfo, prop);
        }

        public FilterExtension AddFilterOr(Expression values1, Expression values2)
        {
            var orExpr = Expression.OrElse(values1, values2);
            _expressions.Add(orExpr);
            return this;
        }

        public LambdaExpression Build()
        {
            if (_expressions.Count > 0)
            {
                var ex = _expressions[0];
                for (var i = 1; i < _expressions.Count; i++)
                {
                    ex = Expression.AndAlso(ex, _expressions[i]);
                }
                var delegateType = typeof(Func<,>).MakeGenericType(_type, typeof(bool));

                return Expression.Lambda(delegateType, ex, _tableParam);
            }
            return null;
        }
    }


    public static class FiltersExtensions
    {

        public static void GlobalFilters(IDbContextFilterTypeCache ctx, ModelBuilder modelBuilder)
        {
            var ctxConstant = Expression.Constant(ctx);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {

                var filterBuilder = new FilterExtension(entityType.ClrType);

                var accountGroupInfoIdProp = entityType.FindProperty("AccountGroupInfoId");
                if (accountGroupInfoIdProp != null && (ctx.FilterType & (int)EnumDbContextFilterType.AccountGroupInfoId) == (int)EnumDbContextFilterType.AccountGroupInfoId)
                {
                    var accountGroupInfoId = Expression.PropertyOrField(ctxConstant, "AccountGroupInfoId");
                    // Chỉ filter khi AccountGroupInfoId > 0; nếu <= 0 thì bypass (admin/system context)
                    var bypassCondition = Expression.LessThanOrEqual(
                        accountGroupInfoId,
                        Expression.Constant(0L));
                    var equalityFilter = filterBuilder.GetFilter("AccountGroupInfoId", accountGroupInfoId);
                    filterBuilder.AddFilterOr(bypassCondition, equalityFilter);
                }

                var isArchiveProp = entityType.FindProperty("Archive");
                if (isArchiveProp != null && (ctx.FilterType & (int)EnumDbContextFilterType.Archive) == (int)EnumDbContextFilterType.Archive)
                {
                    filterBuilder.AddFilter("Archive", Expression.Constant(false));
                }

                entityType.SetQueryFilter(filterBuilder.Build());
            }
        }

    }
}
