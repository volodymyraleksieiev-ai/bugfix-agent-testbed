using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public class ReadingAggregatorEmptyTests
{
    [Fact]
    public void Summarize_EmptyCollection_ReturnsZeroedStatistics()
    {
        var result = ReadingAggregator.Summarize(Array.Empty<double>());

        Assert.Equal(0, result.Count);
        Assert.Equal(0, result.Average);
        Assert.Equal(0, result.Max);
    }
}
