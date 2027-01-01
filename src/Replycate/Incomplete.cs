namespace Replycate;

/// <summary>Refusal because what has this name is not complete yet.</summary>
public readonly struct Incomplete(string name) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Incomplete() : this("") { }

    public object Content() => name is { } given ? given : throw new UnmadeRefusalException(nameof(Incomplete));

    public override string ToString() => $"{nameof(Incomplete)} {{ {name} }}";
}

/// <summary>Refusal because what has this id or key is not complete yet.</summary>
public readonly struct Incomplete<T>(T name) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Incomplete() : this(default(T) is { } empty ? empty : throw new UnmadeRefusalException(nameof(Incomplete))) { }

    public object Content() => name is { } given ? given : throw new UnmadeRefusalException(nameof(Incomplete));

    public override string ToString() => $"{nameof(Incomplete)} {{ {name} }}";
}
