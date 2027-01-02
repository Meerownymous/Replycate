namespace Replycate;

/// <summary>Refusal because something that the wish needs does not answer, with the reason.</summary>
public readonly struct Unavailable(string reason) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Unavailable() : this("") { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(Unavailable));

    public override string ToString() => $"{nameof(Unavailable)} {{ {reason} }}";
}

/// <summary>Refusal because something that the wish needs does not answer, with the reason as a record.</summary>
public readonly struct Unavailable<T>(T reason) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Unavailable() : this(default(T) is { } empty ? empty : throw new UnmadeRefusalException(nameof(Unavailable))) { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(Unavailable));

    public override string ToString() => $"{nameof(Unavailable)} {{ {reason} }}";
}
