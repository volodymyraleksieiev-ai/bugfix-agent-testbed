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

        List<string> fields = [];
        System.Text.StringBuilder current = new();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                fields.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        fields.Add(current.ToString().Trim());

        return fields;
    }
}