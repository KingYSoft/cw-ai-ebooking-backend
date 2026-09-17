using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using SjcEBooking.Application.Common.Dto;

namespace SjcEBooking.Application.Common
{
    public static class QueryFilterExtensions
    {
        public static IQueryable<T> ApplyFilters<T>(
            this IQueryable<T> query,
            List<QueryFilterDto> filters,
            HashSet<string> allowedKeys = null)
        {
            if (filters == null || filters.Count == 0)
                return query;

            foreach (var f in filters)
            {
                if (string.IsNullOrWhiteSpace(f.key))
                    continue;
                if (string.IsNullOrWhiteSpace(f.val))
                    continue;

                if (allowedKeys != null && !allowedKeys.Contains(f.key))
                    continue;

                var property = typeof(T).GetProperty(f.key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (property == null)
                    continue;

                query = ApplyFilter(query, f, property);
            }

            return query;
        }

        private static IQueryable<T> ApplyFilter<T>(IQueryable<T> query, QueryFilterDto filter, PropertyInfo property)
        {
            var param = Expression.Parameter(typeof(T), "x");
            var member = Expression.Property(param, property);
            var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

            if (propertyType == typeof(string))
            {
                return ApplyStringFilter(query, filter, param, member);
            }

            if (propertyType == typeof(int) || propertyType == typeof(long) || propertyType == typeof(decimal) || propertyType == typeof(double) || propertyType == typeof(float))
            {
                return ApplyNumericFilter(query, filter, param, member, property.PropertyType);
            }

            if (propertyType == typeof(DateTime))
            {
                return ApplyDateTimeFilter(query, filter, param, member, property.PropertyType);
            }

            return query;
        }

        private static IQueryable<T> ApplyStringFilter<T>(IQueryable<T> query, QueryFilterDto filter, ParameterExpression param, MemberExpression member)
        {
            var val = Expression.Constant(filter.val);

            Expression body;
            switch (filter.op)
            {
                case "=":
                case "Equal":
                    body = Expression.Equal(member, val);
                    break;
                case "In":
                    var values = filter.val
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .Where(x => x.Length > 0)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    if (values.Count == 0)
                    {
                        return query;
                    }

                    body = values
                        .Select(value => (Expression)Expression.Equal(member, Expression.Constant(value)))
                        .Aggregate(Expression.OrElse);
                    break;
                case "!=":
                case "Not Equal":
                    body = Expression.NotEqual(member, val);
                    break;
                case "Contain":
                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                    body = Expression.Call(member, containsMethod, val);
                    break;
                case "Not Contain":
                    var containsMethod2 = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                    body = Expression.Not(Expression.Call(member, containsMethod2, val));
                    break;
                default:
                    return query;
            }

            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
            return query.Where(lambda);
        }

        private static IQueryable<T> ApplyNumericFilter<T>(IQueryable<T> query, QueryFilterDto filter, ParameterExpression param, MemberExpression member, Type propertyType)
        {
            var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

            Expression body;
            switch (filter.op)
            {
                case "=":
                case "Equal":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        try
                        {
                            var parsedValue = Convert.ChangeType(filter.val, underlyingType);
                            var val = Expression.Constant(parsedValue, propertyType);
                            body = Expression.Equal(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                        catch
                        {
                            return query;
                        }
                    }
                    return query;
                case "!=":
                case "Not Equal":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        try
                        {
                            var parsedValue = Convert.ChangeType(filter.val, underlyingType);
                            var val = Expression.Constant(parsedValue, propertyType);
                            body = Expression.NotEqual(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                        catch
                        {
                            return query;
                        }
                    }
                    return query;
                case ">":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        try
                        {
                            var parsedValue = Convert.ChangeType(filter.val, underlyingType);
                            var val = Expression.Constant(parsedValue, propertyType);
                            body = Expression.GreaterThan(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                        catch
                        {
                            return query;
                        }
                    }
                    return query;
                case "<":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        try
                        {
                            var parsedValue = Convert.ChangeType(filter.val, underlyingType);
                            var val = Expression.Constant(parsedValue, propertyType);
                            body = Expression.LessThan(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                        catch
                        {
                            return query;
                        }
                    }
                    return query;
                case ">=":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        try
                        {
                            var parsedValue = Convert.ChangeType(filter.val, underlyingType);
                            var val = Expression.Constant(parsedValue, propertyType);
                            body = Expression.GreaterThanOrEqual(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                        catch
                        {
                            return query;
                        }
                    }
                    return query;
                case "<=":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        try
                        {
                            var parsedValue = Convert.ChangeType(filter.val, underlyingType);
                            var val = Expression.Constant(parsedValue, propertyType);
                            body = Expression.LessThanOrEqual(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                        catch
                        {
                            return query;
                        }
                    }
                    return query;
                case "between":
                    if (!string.IsNullOrWhiteSpace(filter.start) && !string.IsNullOrWhiteSpace(filter.end))
                    {
                        try
                        {
                            var startValue = Convert.ChangeType(filter.start, underlyingType);
                            var endValue = Convert.ChangeType(filter.end, underlyingType);
                            var startVal = Expression.Constant(startValue, propertyType);
                            var endVal = Expression.Constant(endValue, propertyType);
                            var startCondition = Expression.GreaterThanOrEqual(member, startVal);
                            var endCondition = Expression.LessThanOrEqual(member, endVal);
                            body = Expression.AndAlso(startCondition, endCondition);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                        catch
                        {
                            return query;
                        }
                    }
                    return query;
                default:
                    return query;
            }
        }

        private static IQueryable<T> ApplyDateTimeFilter<T>(IQueryable<T> query, QueryFilterDto filter, ParameterExpression param, MemberExpression member, Type propertyType)
        {
            Expression body;
            switch (filter.op)
            {
                case "=":
                case "Equal":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        if (DateTime.TryParse(filter.val, out var parsedDate))
                        {
                            var val = Expression.Constant(parsedDate, propertyType);
                            body = Expression.Equal(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                    }
                    return query;
                case "!=":
                case "Not Equal":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        if (DateTime.TryParse(filter.val, out var parsedDate))
                        {
                            var val = Expression.Constant(parsedDate, propertyType);
                            body = Expression.NotEqual(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                    }
                    return query;
                case ">":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        if (DateTime.TryParse(filter.val, out var parsedDate))
                        {
                            var val = Expression.Constant(parsedDate, propertyType);
                            body = Expression.GreaterThan(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                    }
                    return query;
                case "<":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        if (DateTime.TryParse(filter.val, out var parsedDate))
                        {
                            var val = Expression.Constant(parsedDate, propertyType);
                            body = Expression.LessThan(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                    }
                    return query;
                case ">=":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        if (DateTime.TryParse(filter.val, out var parsedDate))
                        {
                            var val = Expression.Constant(parsedDate, propertyType);
                            body = Expression.GreaterThanOrEqual(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                    }
                    return query;
                case "<=":
                    if (!string.IsNullOrWhiteSpace(filter.val))
                    {
                        if (DateTime.TryParse(filter.val, out var parsedDate))
                        {
                            var val = Expression.Constant(parsedDate, propertyType);
                            body = Expression.LessThanOrEqual(member, val);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                    }
                    return query;
                case "between":
                    if (!string.IsNullOrWhiteSpace(filter.start) && !string.IsNullOrWhiteSpace(filter.end))
                    {
                        if (DateTime.TryParse(filter.start, out var startDate) && DateTime.TryParse(filter.end, out var endDate))
                        {
                            var startVal = Expression.Constant(startDate, propertyType);
                            var endVal = Expression.Constant(endDate, propertyType);
                            var startCondition = Expression.GreaterThanOrEqual(member, startVal);
                            var endCondition = Expression.LessThanOrEqual(member, endVal);
                            body = Expression.AndAlso(startCondition, endCondition);
                            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
                            return query.Where(lambda);
                        }
                    }
                    return query;
                default:
                    return query;
            }
        }
    }
}
