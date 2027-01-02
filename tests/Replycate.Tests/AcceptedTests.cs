using OneOf;
using Xunit;

namespace Replycate.Tests;

public sealed class AcceptedTests
{
    [Fact]
    public void Equals_Holds_ForTheSameContentInAnOutcome() =>
        Assert.Equal<OneOf<Accepted<int>, Conflict>>(new Accepted<int>(7), new Accepted<int>(7));

    [Fact]
    public void Equals_Fails_ForTheContentAlone() => Assert.NotEqual<OneOf<Accepted<int>, int>>(new Accepted<int>(7), 7);
}
