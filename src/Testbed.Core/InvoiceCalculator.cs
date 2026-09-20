namespace Testbed.Core;

/// <summary>A line on an invoice.</summary>
/// <param name="Description">What is being charged for.</param>
/// <param name="UnitPrice">Price of a single unit.</param>
/// <param name="Quantity">Number of units.</param>
public sealed record InvoiceLine(string Description, decimal UnitPrice, int Quantity);

/// <summary>Calculates invoice totals.</summary>
public static class InvoiceCalculator
{
    /// <summary>Adds up the lines and applies tax.</summary>
    /// <param name="lines">The invoice lines.</param>
    /// <param name="taxRate">Tax rate as a fraction, for example 0.2 for twenty percent.</param>
    /// <returns>The total payable, rounded to two decimal places.</returns>
    public static decimal Total(IReadOnlyList<InvoiceLine> lines, decimal taxRate)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentOutOfRangeException.ThrowIfNegative(taxRate);

        double running = 0;

        foreach (InvoiceLine line in lines)
        {
            running += (double)line.UnitPrice * line.Quantity;
        }

        running *= 1 + (double)taxRate;

        return (decimal)Math.Round(running, 2);
    }
}
