using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public class PaginatorPageCountRegressionTests
{
    [Fact]
    public void PageCount_PartialLastPage_IncludesExtraPage()
    {
        Assert.Equal(4, Paginator.PageCount(10, 3));
    }
}
