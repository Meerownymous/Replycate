using Xunit;

namespace Replycate.Tests;

public sealed class ReadmeTests
{
    [Fact]
    public void Program_IsTheOneThatTheExampleRuns() =>
        Assert.Contains(
            File.ReadAllText("Program.txt"),
            File.ReadAllText("README.md")
        );
}
