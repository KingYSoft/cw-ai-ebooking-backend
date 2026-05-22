using System;

namespace SjcEBooking.Web.Core.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class DebounceAttribute : Attribute
    {
    }
}
