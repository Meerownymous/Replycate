namespace Replycate;

/// <summary>Refusal because this person may not do what the wish asks for, with the reason.</summary>
public readonly struct Forbidden(string reason) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Forbidden() : this("") { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(Forbidden));

    public override string ToString() => $"{nameof(Forbidden)} {{ {reason} }}";
}

/// <summary>Refusal because this person may not do what the wish asks for, with the reason as a record.</summary>
public readonly struct Forbidden<T>(T reason) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Forbidden() : this(default(T) is { } empty ? empty : throw new UnmadeRefusalException(nameof(Forbidden))) { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(Forbidden));

    public override string ToString() => $"{nameof(Forbidden)} {{ {reason} }}";
}
