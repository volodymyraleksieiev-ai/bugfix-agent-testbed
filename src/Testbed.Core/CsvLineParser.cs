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
        int i = 0;

        while (true)
        {
            string field;

            if (i < line.Length && line[i] == '"')
            {
                i++;
                var sb = new System.Text.StringBuilder();

                while (i < line.Length)
                {
                    if (line[i] == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            sb.Append('"');
                            i += 2;
                        }
                        else
                        {
                            i++;
                            break;
                        }
                    }
                    else
                    {
                        sb.Append(line[i]);
                        i++;
                    }
                }

                while (i < line.Length && line[i] != ',')
                {
                    i++;
                }

                field = sb.ToString();
            }
            else
            {
                int start = i;

                while (i < line.Length && line[i] != ',')
                {
                    i++;
                }

                field = line.Substring(start, i - start).Trim();
            }

            fields.Add(field);

            if (i >= line.Length)
            {
                break;
            }

            i++;
        }

        return fields;
    }
}