using SjcEBooking.Application.Logs;
using SjcEBooking.Application.Logs.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Linq;
using Xunit;

namespace SjcEBooking.Tests.Logs
{
    public class AuditLogQueryFilterHelper_Tests
    {
        [Fact]
        public void Apply_ShouldFilterByTextNumberAndDateRange()
        {
            var logs = new[]
            {
                new AUDIT_LOG
                {
                    Id = 1,
                    ServiceName = "OrderService",
                    MethodName = "Create",
                    ClientIpAddress = "10.0.0.1",
                    ClientName = "PC-A",
                    ExecutionDuration = 120,
                    ExecutionTime = new DateTime(2026, 4, 1, 8, 0, 0),
                },
                new AUDIT_LOG
                {
                    Id = 2,
                    ServiceName = "OrderService",
                    MethodName = "Preview",
                    ClientIpAddress = "10.0.0.2",
                    ClientName = "PC-B",
                    ExecutionDuration = 300,
                    ExecutionTime = new DateTime(2026, 4, 3, 10, 0, 0),
                },
                new AUDIT_LOG
                {
                    Id = 3,
                    ServiceName = "AuditService",
                    MethodName = "Preview",
                    ClientIpAddress = "10.0.0.3",
                    ClientName = "PC-C",
                    ExecutionDuration = 300,
                    ExecutionTime = new DateTime(2026, 4, 6, 10, 0, 0),
                },
            }.AsQueryable();

            var input = new LogsQueryAuditLogInput
            {
                filters =
                {
                    new LogsQueryAuditLogFilterInput { key = "servicename", op = "Contain", val = "Order" },
                    new LogsQueryAuditLogFilterInput { key = "methodname", op = "Equal", val = "Preview" },
                    new LogsQueryAuditLogFilterInput { key = "executionduration", op = ">=", val = "300" },
                    new LogsQueryAuditLogFilterInput { key = "executiontime", op = "between", start = "2026-04-02", end = "2026-04-04" },
                }
            };

            var result = AuditLogQueryFilterHelper.Apply(logs, input).ToList();

            Assert.Single(result);
            Assert.Equal(2, result[0].Id);
        }
    }
}
