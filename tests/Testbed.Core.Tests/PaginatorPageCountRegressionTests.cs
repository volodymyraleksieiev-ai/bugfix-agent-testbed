using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public class PaginatorPageCountRegressionTests
{
    [Fact]
    public void PageCount_PartialLastPage_IncludesIt()
    {
        Assert.Equal(4, Paginator.PageCount(10, 3));
    }

    [Fact]
    public void PageCount_ExactMultiple_DoesNotAddExtraPage()
    {
        Assert.Equal(3, Paginator.PageCount(9, 3));
    }

    [Fact]
    public void PageCount_Zero_ReturnsZero()
    {
        Assert.Equal(0, Paginator.PageCount(0, 5));
    }

    [Fact]
    public void PageCount_LargeTotalItems_DoesNotOverflow()
    {
        // Ceiling of int.MaxValue / 2. A naive (totalItems + pageSize - 1) / pageSize
        // computation overflows here (wraps to int.MinValue before dividing), yielding
        // -1073741824 instead of the correct 1073741824.
        Assert.Equal(1073741824, Paginator.PageCount(int.MaxValue, 2));
    }
}
