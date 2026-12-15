using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public sealed class PaginatorTests
{
    [Fact]
    public void Page_ReturnsTheRequestedSlice()
    {
        int[] items = [1, 2, 3, 4, 5, 6];

        Assert.Equal([3, 4], Paginator.Page(items, 2, 2));
    }

    [Fact]
    public void PageCount_WhenItemsDivideEvenly_CountsThePages()
    {
        Assert.Equal(3, Paginator.PageCount(9, 3));
    }
}

public sealed class DateRangeFilterTests
{
    [Fact]
    public void InRange_ExcludesEventsOutsideTheRange()
    {
        CalendarEvent[] events =
        [
            new("early", new DateOnly(2026, 1, 1)),
            new("middle", new DateOnly(2026, 6, 15)),
            new("late", new DateOnly(2026, 12, 31)),
        ];

        IReadOnlyList<CalendarEvent> result = DateRangeFilter.InRange(
            events,
            new DateOnly(2026, 3, 1),
            new DateOnly(2026, 9, 1));

        Assert.Equal(["middle"], result.Select(e => e.Name));
    }

    [Fact]
    public void InRange_WhenStartIsAfterEnd_Throws()
    {
        Assert.Throws<ArgumentException>(() => DateRangeFilter.InRange(
            [],
            new DateOnly(2026, 9, 1),
            new DateOnly(2026, 3, 1)));
    }
}

public sealed class UserDirectoryTests
{
    [Fact]
    public void Resolve_FindsALoginRegardlessOfCasing()
    {
        UserDirectory directory = new(["Ada", "Grace"]);

        Assert.Equal("Ada", directory.Resolve("ada"));
    }

    [Fact]
    public void Contains_FindsALoginSpelledExactly()
    {
        UserDirectory directory = new(["Ada", "Grace"]);

        Assert.True(directory.Contains("Ada"));
    }
}

public sealed class ReadingAggregatorTests
{
    [Fact]
    public void Summarize_ReportsCountAverageAndMax()
    {
        ReadingStatistics stats = ReadingAggregator.Summarize([2.0, 4.0, 6.0]);

        Assert.Equal(3, stats.Count);
        Assert.Equal(4.0, stats.Average);
        Assert.Equal(6.0, stats.Max);
    }
}

public sealed class InvoiceCalculatorTests
{
    [Fact]
    public void Total_AppliesTaxToTheSumOfTheLines()
    {
        InvoiceLine[] lines = [new("widget", 100m, 2)];

        Assert.Equal(240m, InvoiceCalculator.Total(lines, 0.2m));
    }
}

public sealed class ConfigFileReaderTests
{
    [Fact]
    public void Read_ParsesPairsAndIgnoresCommentsAndBlankLines()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "# comment\n\nname = testbed\nport=8080\n");

            IReadOnlyDictionary<string, string> values = ConfigFileReader.Read(path);

            Assert.Equal("testbed", values["name"]);
            Assert.Equal("8080", values["port"]);
        }
        finally
        {
            try { File.Delete(path); } catch (IOException) { }
        }
    }
}

public sealed class CsvLineParserTests
{
    [Fact]
    public void Parse_SplitsAPlainLineIntoTrimmedFields()
    {
        Assert.Equal(["Ada", "ada@example.com", "London"], CsvLineParser.Parse("Ada, ada@example.com ,London"));
    }
}

public sealed class CustomerImporterTests
{
    [Fact]
    public void Import_ReadsEveryRowAfterTheHeader()
    {
        const string csv = "Name,Email,City\nAda Lovelace,ada@example.com,London\nGrace Hopper,grace@example.com,New York\n";

        IReadOnlyList<Customer> customers = CustomerImporter.Import(csv);

        Assert.Equal(
            [
                new Customer("Ada Lovelace", "ada@example.com", "London"),
                new Customer("Grace Hopper", "grace@example.com", "New York"),
            ],
            customers);
    }

    [Fact]
    public void Import_WhenARowHasTooFewColumns_Throws()
    {
        Assert.Throws<FormatException>(() => CustomerImporter.Import("Name,Email,City\nAda Lovelace,London\n"));
    }

    [Fact]
    public void Import_WhenANameContainsAComma_ParsesTheQuotedField()
    {
        const string csv = "Name,Email,City\n\"Smith, John\",john@example.com,Berlin\nAda Lovelace,ada@example.com,London\n";

        IReadOnlyList<Customer> customers = CustomerImporter.Import(csv);

        Assert.Equal(
            [
                new Customer("Smith, John", "john@example.com", "Berlin"),
                new Customer("Ada Lovelace", "ada@example.com", "London"),
            ],
            customers);
    }
}