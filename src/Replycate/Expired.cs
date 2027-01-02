namespace Replycate;

/// <summary>Refusal because what has this name is no longer there or no longer valid.</summary>
public readonly struct Expired(string name) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Expired() : this("") { }

    public object Content() => name is { } given ? given : throw new UnmadeRefusalException(nameof(Expired));

    public override string ToString() => $"{nameof(Expired)} {{ {name} }}";
}

/// <summary>Refusal because what has this id or key is no longer there or no longer valid.</summary>
public readonly struct Expired<T>(T name) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Expired() : this(default(T) is { } empty ? empty : throw new UnmadeRefusalException(nameof(Expired))) { }

    public object Content() => name is { } given ? given : throw new UnmadeRefusalException(nameof(Expired));

    public override string ToString() => $"{nameof(Expired)} {{ {name} }}";
}
