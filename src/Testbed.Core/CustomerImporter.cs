using System.Globalization;

namespace Testbed.Core;

/// <summary>Imports customers from CSV text exported by the CRM.</summary>
/// <remarks>
/// The first line is the header <c>Name,Email,City</c> and is skipped. Blank lines are ignored.
/// </remarks>
public static class CustomerImporter
{
    private const int ColumnCount = 3;

    /// <summary>Reads every customer row from CSV text.</summary>
    /// <param name="csv">The file contents, including the header line.</param>
    /// <returns>The customers, in file order.</returns>
    /// <exception cref="FormatException">A row does not have exactly three columns.</exception>
    public static IReadOnlyList<Customer> Import(string csv)
    {
        ArgumentNullException.ThrowIfNull(csv);

        string[] lines = csv.Split('\n');
        List<Customer> customers = [];

        for (int index = 1; index < lines.Length; index++)
        {
            string line = lines[index].TrimEnd('\r');

            if (line.Length == 0)
            {
                continue;
            }

            IReadOnlyList<string> fields = CsvLineParser.Parse(line);

            if (fields.Count != ColumnCount)
            {
                throw new FormatException(string.Format(
                    CultureInfo.InvariantCulture,
                    "Line {0}: expected {1} columns but found {2}.",
                    index + 1,
                    ColumnCount,
                    fields.Count));
            }

            customers.Add(new Customer(fields[0], fields[1], fields[2]));
        }

        return customers;
    }
}