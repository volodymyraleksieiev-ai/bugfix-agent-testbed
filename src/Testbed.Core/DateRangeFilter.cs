namespace Testbed.Core;

/// <summary>An event with a timestamp.</summary>
/// <param name="Name">Event name.</param>
/// <param name="OccurredAt">When it happened.</param>
public sealed record CalendarEvent(string Name, DateOnly OccurredAt);

/// <summary>Filters events by date.</summary>
public static class DateRangeFilter
{
    /// <summary>Returns the events that fall inside an inclusive date range.</summary>
    /// <param name="events">Events to filter.</param>
    /// <param name="from">First date of the range, inclusive.</param>
    /// <param name="to">Last date of the range, inclusive.</param>
    /// <returns>The events inside the range, in their original order.</returns>
    public static IReadOnlyList<CalendarEvent> InRange(
        IReadOnlyList<CalendarEvent> events,
        DateOnly from,
        DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(events);

        if (from > to)
        {
            throw new ArgumentException("The start of the range must not be after its end.", nameof(from));
        }

        return events
            .Where(e => e.OccurredAt >= from && e.OccurredAt <= to)
            .ToList();
    }
}
