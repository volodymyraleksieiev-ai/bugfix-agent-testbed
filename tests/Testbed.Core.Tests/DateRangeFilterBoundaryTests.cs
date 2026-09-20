using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public class DateRangeFilterBoundaryTests
{
    [Fact]
    public void InRange_IncludesEventsOnBoundaryDates()
    {
        var from = new DateOnly(2026, 3, 1);
        var to = new DateOnly(2026, 9, 1);
        var events = new[]
        {
            new CalendarEvent("Start", from),
            new CalendarEvent("End", to),
        };

        var result = DateRangeFilter.InRange(events, from, to);

        Assert.Equal(2, result.Count);
    }
}
