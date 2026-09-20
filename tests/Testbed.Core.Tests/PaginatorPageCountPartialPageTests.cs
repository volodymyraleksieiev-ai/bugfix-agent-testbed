using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public class PaginatorPageCountPartialPageTests
{
    [Fact]
    public void PageCount_WithPartialLastPage_IncludesExtraPage()
    {
        var result = Paginator.PageCount(10, 3);

        Assert.Equal(4, result);
    }
}
