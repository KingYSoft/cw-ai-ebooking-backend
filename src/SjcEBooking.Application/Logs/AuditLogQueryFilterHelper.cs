using SjcEBooking.Application.Logs.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;

namespace SjcEBooking.Application.Logs
{
    public static class AuditLogQueryFilterHelper
    {
        public static IQueryable<AUDIT_LOG> Apply(IQueryable<AUDIT_LOG> query, LogsQueryAuditLogInput input)
        {
            if (input?.filters == null || input.filters.Count == 0)
            {
                return query;
            }

            foreach (var filter in input.filters)
            {
                if (filter == null || string.IsNullOrWhiteSpace(filter.key))
                {
                    continue;
                }

                switch (filter.key.ToLowerInvariant())
                {
                    case "servicename":
                        query = ApplyString(query, filter, x => x.ServiceName);
                        break;
                    case "methodname":
                        query = ApplyString(query, filter, x => x.MethodName);
                        break;
                    case "clientipaddress":
                        query = ApplyString(query, filter, x => x.ClientIpAddress);
                        break;
                    case "clientname":
                        query = ApplyString(query, filter, x => x.ClientName);
                        break;
                    case "executionduration":
                        query = ApplyInt(query, filter, x => x.ExecutionDuration);
                        break;
                    case "executiontime":
                        query = ApplyDateRange(query, filter, x => x.ExecutionTime);
                        break;
                }
            }

            return query;
        }

        private static IQueryable<AUDIT_LOG> ApplyString(
            IQueryable<AUDIT_LOG> query,
            LogsQueryAuditLogFilterInput filter,
            Expression<Func<AUDIT_LOG, string>> selector)
        {
            if (string.IsNullOrWhiteSpace(filter.val))
            {
                return query;
            }

            var value = filter.val.Trim();
            var parameter = Expression.Parameter(typeof(AUDIT_LOG), "x");
            var member = ReplaceParameter(selector, parameter);
            var empty = Expression.Constant(string.Empty);
            var coalesce = Expression.Coalesce(member, empty);
            var constant = Expression.Constant(value);

            switch ((filter.op ?? "Contain").Trim())
            {
                case "Equal":
                case "=":
                    return query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                        Expression.Equal(coalesce, constant),
                        parameter));
                case "Not Equal":
                    return query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                        Expression.NotEqual(coalesce, constant),
                        parameter));
                case "Not Contain":
                    return query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                        Expression.Not(
                            Expression.Call(coalesce, nameof(string.Contains), Type.EmptyTypes, constant)),
                        parameter));
                case "Contain":
                default:
                    return query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                        Expression.Call(coalesce, nameof(string.Contains), Type.EmptyTypes, constant),
                        parameter));
            }
        }

        private static IQueryable<AUDIT_LOG> ApplyInt(
            IQueryable<AUDIT_LOG> query,
            LogsQueryAuditLogFilterInput filter,
            Expression<Func<AUDIT_LOG, int>> selector)
        {
            if (!int.TryParse(filter.val, out var value))
            {
                return query;
            }

            var parameter = Expression.Parameter(typeof(AUDIT_LOG), "x");
            var member = ReplaceParameter(selector, parameter);
            var constant = Expression.Constant(value);
            switch ((filter.op ?? "=").Trim())
            {
                case ">=":
                    return query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                        Expression.GreaterThanOrEqual(member, constant),
                        parameter));
                case "<=":
                    return query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                        Expression.LessThanOrEqual(member, constant),
                        parameter));
                case "=":
                case "Equal":
                default:
                    return query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                        Expression.Equal(member, constant),
                        parameter));
            }
        }

        private static IQueryable<AUDIT_LOG> ApplyDateRange(
            IQueryable<AUDIT_LOG> query,
            LogsQueryAuditLogFilterInput filter,
            Expression<Func<AUDIT_LOG, DateTime>> selector)
        {
            var hasStart = TryParseDate(filter.start, out var startDate);
            var hasEnd = TryParseDate(filter.end, out var endDate);
            var parameter = Expression.Parameter(typeof(AUDIT_LOG), "x");
            var member = ReplaceParameter(selector, parameter);

            if (hasStart)
            {
                query = query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                    Expression.GreaterThanOrEqual(member, Expression.Constant(startDate)),
                    parameter));
            }

            if (hasEnd)
            {
                var inclusiveEnd = endDate.Date.AddDays(1);
                query = query.Where(Expression.Lambda<Func<AUDIT_LOG, bool>>(
                    Expression.LessThan(member, Expression.Constant(inclusiveEnd)),
                    parameter));
            }

            return query;
        }

        private static bool TryParseDate(string value, out DateTime date)
        {
            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        private static Expression ReplaceParameter<TProperty>(Expression<Func<AUDIT_LOG, TProperty>> selector, ParameterExpression parameter)
        {
            return new ReplaceParameterVisitor(selector.Parameters[0], parameter).Visit(selector.Body);
        }

        private sealed class ReplaceParameterVisitor : ExpressionVisitor
        {
            private readonly ParameterExpression _source;
            private readonly ParameterExpression _target;

            public ReplaceParameterVisitor(ParameterExpression source, ParameterExpression target)
            {
                _source = source;
                _target = target;
            }

            protected override Expression VisitParameter(ParameterExpression node)
            {
                return node == _source ? _target : base.VisitParameter(node);
            }
        }
    }
}
