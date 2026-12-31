using System.Globalization;

namespace Testbed.Core;

/// <summary>Splits a sequence into fixed-size pages.</summary>
public static class Paginator
{
    /// <summary>Returns the number of pages needed to hold <paramref name="totalItems"/>.</summary>
    /// <param name="totalItems">Total number of items. Must not be negative.</param>
    /// <param name="pageSize">Items per page. Must be greater than zero.</param>
    /// <returns>The page count.</returns>
    public static int PageCount(int totalItems, int pageSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalItems);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        if (totalItems == 0)
        {
            return 0;
        }

        return ((totalItems - 1) / pageSize) + 1;
    }

    /// <summary>Returns a single page of items.</summary>
    /// <param name="items">Source items.</param>
    /// <param name="pageNumber">One-based page number.</param>
    /// <param name="pageSize">Items per page.</param>
    /// <returns>The items on that page.</returns>
    public static IReadOnlyList<T> Page<T>(IReadOnlyList<T> items, int pageNumber, int pageSize)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageNumber);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        return items.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
    }

    /// <summary>Describes a page for display, for example "Page 2 of 5".</summary>
    /// <param name="pageNumber">One-based page number.</param>
    /// <param name="totalItems">Total number of items.</param>
    /// <param name="pageSize">Items per page.</param>
    /// <returns>A human-readable description.</returns>
    public static string Describe(int pageNumber, int totalItems, int pageSize)
    {
        return string.Format(
            CultureInfo.InvariantCulture,
            "Page {0} of {1}",
            pageNumber,
            PageCount(totalItems, pageSize));
    }
}
