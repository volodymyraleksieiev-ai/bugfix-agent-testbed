using System.Text;

namespace Testbed.Core;

/// <summary>Reads simple key=value configuration files.</summary>
public static class ConfigFileReader
{
    /// <summary>Reads every key=value pair from a file.</summary>
    /// <remarks>
    /// The file is released before this method returns, so the caller is free to move or delete it.
    /// </remarks>
    /// <param name="path">Path to the file.</param>
    /// <returns>The pairs, in the order they appear. Blank lines and #comments are ignored.</returns>
    public static IReadOnlyDictionary<string, string> Read(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        Dictionary<string, string> values = new(StringComparer.OrdinalIgnoreCase);

        using (StreamReader reader = new(path, Encoding.UTF8))
        {
            string? line;

            while ((line = reader.ReadLine()) is not null)
            {
                string trimmed = line.Trim();

                if (trimmed.Length == 0 || trimmed.StartsWith('#'))
                {
                    continue;
                }

                int separator = trimmed.IndexOf('=', StringComparison.Ordinal);

                if (separator <= 0)
                {
                    continue;
                }

                values[trimmed[..separator].Trim()] = trimmed[(separator + 1)..].Trim();
            }
        }

        return values;
    }
}
