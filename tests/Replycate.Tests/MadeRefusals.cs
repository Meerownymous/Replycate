using Xunit;

namespace Replycate.Tests;

/// <summary>Each kind of refusal with a text and with a number, its kind and its content.</summary>
public sealed class MadeRefusals() : TheoryData<(IRefusal Refusal, string Kind, object Content)>(
    (new NoSuch("tea"), "NoSuch", "tea"),
    (new NoSuch<int>(7), "NoSuch", 7),
    (new Incomplete("tea"), "Incomplete", "tea"),
    (new Incomplete<int>(7), "Incomplete", 7),
    (new Expired("tea"), "Expired", "tea"),
    (new Expired<int>(7), "Expired", 7),
    (new TooMany("tea"), "TooMany", "tea"),
    (new TooMany<int>(7), "TooMany", 7),
    (new Unavailable("tea"), "Unavailable", "tea"),
    (new Unavailable<int>(7), "Unavailable", 7),
    (new Unacceptable("tea"), "Unacceptable", "tea"),
    (new Unacceptable<int>(7), "Unacceptable", 7),
    (new Forbidden("tea"), "Forbidden", "tea"),
    (new Forbidden<int>(7), "Forbidden", 7),
    (new Conflict("tea"), "Conflict", "tea"),
    (new Conflict<int>(7), "Conflict", 7)
);
