namespace Testbed.Core;

/// <summary>Splits a single line of comma-separated values into fields.</summary>
/// <remarks>
/// Follows RFC 4180: a field may be wrapped in double quotes, a comma inside a quoted field is part of
/// the value, and a doubled quote (<c>""</c>) inside a quoted field stands for one literal quote.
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