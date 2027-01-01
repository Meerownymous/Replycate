namespace Replycate;

/// <summary>Refusal because the wish no longer fits the data, with the reason.</summary>
public readonly struct Conflict(string reason) : IRefusal
{
    /// <summary>Refusal without a reason, whose content is the empty text.</summary>
    public Conflict() : this("") { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(Conflict));

    public override string ToString() => $"{nameof(Conflict)} {{ {reason} }}";
}

/// <summary>Refusal because the wish no longer fits the data, with the reason as a record.</summary>
public readonly struct Conflict<T>(T reason) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Conflict() : this(default(T) is { } empty ? empty : throw new UnmadeRefusalException(nameof(Conflict))) { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(Conflict));

    public override string ToString() => $"{nameof(Conflict)} {{ {reason} }}";
}
