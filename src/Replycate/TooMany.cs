namespace Replycate;

/// <summary>Refusal because a limit is reached, with the reason.</summary>
public readonly struct TooMany(string reason) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public TooMany() : this("") { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(TooMany));

    public override string ToString() => $"{nameof(TooMany)} {{ {reason} }}";
}

/// <summary>Refusal because a limit is reached, with the reason as a record.</summary>
public readonly struct TooMany<T>(T reason) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public TooMany() : this(default(T) is { } empty ? empty : throw new UnmadeRefusalException(nameof(TooMany))) { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(TooMany));

    public override string ToString() => $"{nameof(TooMany)} {{ {reason} }}";
}
