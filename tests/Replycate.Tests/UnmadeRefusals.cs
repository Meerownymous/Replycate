using Xunit;

namespace Replycate.Tests;

/// <summary>Each kind of refusal as C# fills an array with it, without a content.</summary>
public sealed class UnmadeRefusals() : TheoryData<IRefusal>(
    default(NoSuch),
    default(NoSuch<string>),
    default(Incomplete),
    default(Incomplete<string>),
    default(Expired),
    default(Expired<string>),
    default(TooMany),
    default(TooMany<string>),
    default(Unavailable),
    default(Unavailable<string>),
    default(Unacceptable),
    default(Unacceptable<string>),
    default(Forbidden),
    default(Forbidden<string>),
    default(Conflict),
    default(Conflict<string>)
);
