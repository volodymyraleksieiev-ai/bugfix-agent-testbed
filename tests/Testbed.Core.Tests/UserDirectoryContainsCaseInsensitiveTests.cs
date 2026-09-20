using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public class UserDirectoryContainsCaseInsensitiveTests
{
    [Fact]
    public void Contains_AgreesWithResolve_WhenCasingDiffers()
    {
        var directory = new UserDirectory(new[] { "Ada" });

        Assert.True(directory.Contains("ada"));
        Assert.Equal("Ada", directory.Resolve("ada"));
    }
}
