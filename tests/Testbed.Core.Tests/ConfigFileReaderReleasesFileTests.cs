using System.IO;
using Testbed.Core;
using Xunit;

namespace Testbed.Core.Tests;

public class ConfigFileReaderReleasesFileTests
{
    [Fact]
    public void Read_ReleasesFileHandle_SoItCanBeDeletedImmediately()
    {
        string path = Path.GetTempFileName();
        File.WriteAllText(path, "key = value");

        ConfigFileReader.Read(path);

        Exception? exception = Record.Exception(() => File.Delete(path));

        Assert.Null(exception);
    }
}
