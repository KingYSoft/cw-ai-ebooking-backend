using System;

namespace SjcEBooking.Application.WhsOrder
{
    internal static class WhsOrderStatus
    {
        public const string Ordered = "Ordered";
        public const string Received = "Received";
        public const string LoadPlanned = "LoadPlanned";
        public const string GeneratedOB = "GeneratedOB";
        public const string Cancelled = "Cancelled";
        public const string PartialGeneratedOB = "PartialGeneratedOB";

        public static bool IsReceived(string status)
        {
            return string.Equals(status?.Trim(), Received, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsCancelled(string status)
        {
            return string.Equals(status?.Trim(), Cancelled, StringComparison.OrdinalIgnoreCase);
        }
    }
}
