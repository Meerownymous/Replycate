using OneOf;
using Xunit;

namespace Replycate.Tests;

public sealed class DoneTests
{
    [Fact]
    public void Equals_Holds_ForTwoInAnOutcome() => Assert.Equal<OneOf<Done, Conflict>>(new Done(), new Done());
}
