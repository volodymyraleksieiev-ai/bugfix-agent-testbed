using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public sealed class InvoiceCalculatorPennyRoundingTests
{
    [Fact]
    public void Total_DoesNotAccumulateBinaryRoundingError()
    {
        var lines = new List<InvoiceLine>();
        for (int i = 0; i < 40; i++)
        {
            lines.Add(new InvoiceLine("Item", 0.01m, 1));
        }

        decimal total = InvoiceCalculator.Total(lines, 0.1125m);

        Assert.Equal(0.44m, total);
    }
}
