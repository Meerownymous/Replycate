using OneOf;
using Xunit;

namespace Replycate.Tests;

public sealed class CreatedTests
{
    [Fact]
    public void Equals_Holds_ForTheSameContentInAnOutcome() =>
        Assert.Equal<OneOf<Created<int>, Conflict>>(new Created<int>(7), new Created<int>(7));

    [Fact]
    public void Equals_Fails_ForTheContentAlone() => Assert.NotEqual<OneOf<Created<int>, int>>(new Created<int>(7), 7);
}
