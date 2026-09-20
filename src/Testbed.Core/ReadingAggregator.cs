namespace Testbed.Core;

/// <summary>Summary statistics over a set of readings.</summary>
/// <param name="Count">Number of readings.</param>
/// <param name="Average">Mean value, or zero when there are no readings.</param>
/// <param name="Max">Largest value, or zero when there are no readings.</param>
public readonly record struct ReadingStatistics(int Count, double Average, double Max);

/// <summary>Aggregates sensor readings.</summary>
public static class ReadingAggregator
{
    /// <summary>Summarizes a set of readings.</summary>
    /// <param name="readings">The readings. May be empty.</param>
    /// <returns>Statistics describing the readings.</returns>
    public static ReadingStatistics Summarize(IReadOnlyCollection<double> readings)
    {
        ArgumentNullException.ThrowIfNull(readings);

        if (readings.Count == 0)
        {
            return new ReadingStatistics(0, 0, 0);
        }

        return new ReadingStatistics(readings.Count, readings.Average(), readings.Max());
    }
}
