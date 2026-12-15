namespace Testbed.Core;

/// <summary>Splits a single line of comma-separated values into fields.</summary>
/// <remarks>
/// A field may be wrapped in double quotes, and a comma inside a quoted field is part of the value.
/// Whitespace around an unquoted field is ignored.
/// </remarks>
public static class CsvLineParser
{
    /// <summary>Parses one CSV line.</summary>
    /// <param name="line">The line, without its line terminator.</param>
    /// <returns>The field values, with quoting removed.</returns>
    public static IReadOnlyList<string> Parse(string line)
    {
        ArgumentNullException.ThrowIfNull(line);

        return line
            .Split(',')
            .Select(field => field.Trim().Trim('"'))
            .ToList();
    }
}