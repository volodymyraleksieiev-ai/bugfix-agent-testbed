using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public class CustomerImporterQuotedFieldTests
{
    [Fact]
    public void Import_HandlesQuotedNameContainingComma()
    {
        string csv = "Name,Email,City\n\"Smith, John\",john@example.com,Berlin\nAda Lovelace,ada@example.com,London\n";

        var customers = CustomerImporter.Import(csv);

        Assert.Equal(2, customers.Count);
        Assert.Equal("Smith, John", customers[0].Name);
        Assert.Equal("john@example.com", customers[0].Email);
        Assert.Equal("Berlin", customers[0].City);
        Assert.Equal("Ada Lovelace", customers[1].Name);
    }
}
