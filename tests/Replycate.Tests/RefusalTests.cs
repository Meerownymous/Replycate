using System.Reflection;
using OneOf;
using Xunit;

namespace Replycate.Tests;

public sealed class RefusalTests
{
    [Theory]
    [ClassData(typeof(MadeRefusals))]
    public void Content_IsWhatItIsMadeOf((IRefusal Refusal, string Kind, object Content) made) =>
        Assert.Equal(made.Content, made.Refusal.Content());

    [Theory]
    [ClassData(typeof(MadeRefusals))]
    public void ToString_NamesItsKindAndItsContent((IRefusal Refusal, string Kind, object Content) made) =>
        Assert.Equal($"{made.Kind} {{ {made.Content} }}", $"{made.Refusal}");

    [Theory]
    [ClassData(typeof(UnmadeRefusals))]
    public void Content_Throws_WhenItWasNeverGivenOne(IRefusal refusal) =>
        Assert.Throws<UnmadeRefusalException>(refusal.Content);

    [Theory]
    [ClassData(typeof(UnmadeRefusals))]
    public void ToString_NamesItsKind_WhenItWasNeverGivenAContent(IRefusal refusal) =>
        Assert.EndsWith(" {  }", $"{refusal}");

    [Fact]
    public void Equals_Holds_ForTheSameContentInAnOutcome() =>
        Assert.Equal<OneOf<int, NoSuch<Guid>, Conflict>>(new Conflict("taken"), new Conflict("taken"));

    [Fact]
    public void Equals_Fails_ForAnotherContent() => Assert.NotEqual(new NoSuch<int>(7), new NoSuch<int>(8));

    [Fact]
    public void Content_IsEmpty_ForAConflictWithoutAReason() => Assert.Equal("", new Conflict().Content());

    [Theory]
    [InlineData(typeof(NoSuch))]
    [InlineData(typeof(NoSuch<int>))]
    [InlineData(typeof(Incomplete))]
    [InlineData(typeof(Incomplete<int>))]
    [InlineData(typeof(Expired))]
    [InlineData(typeof(Expired<int>))]
    [InlineData(typeof(TooMany))]
    [InlineData(typeof(TooMany<int>))]
    [InlineData(typeof(Unavailable))]
    [InlineData(typeof(Unavailable<int>))]
    [InlineData(typeof(Unacceptable))]
    [InlineData(typeof(Unacceptable<int>))]
    [InlineData(typeof(Forbidden))]
    [InlineData(typeof(Forbidden<int>))]
    [InlineData(typeof(Conflict<int>))]
    public void Constructor_DoesNotCompile_WithoutAContent(Type refusal) =>
        Assert.Contains(
            refusal.GetConstructors()
                .Where(constructor => constructor.GetParameters().Length == 0)
                .SelectMany(constructor => constructor.GetCustomAttributes<ObsoleteAttribute>()),
            obsolete => obsolete.IsError
        );
}
