namespace Replycate;

/// <summary>Refusal of a wish that breaks a rule, with the reason.</summary>
public readonly struct Unacceptable(string reason) : IRefusal
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Unacceptable() : this("") { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(Unacceptable));

    public override string ToString() => $"{nameof(Unacceptable)} {{ {reason} }}";
}

/// <summary>Refusal of a wish that breaks a rule, with the reason as a record.</summary>
public readonly struct Unacceptable<T>(T reason) : IRefusal where T : notnull
{
    /// <summary>Refusal without a content, which does not compile.</summary>
    [Obsolete("Say why.", true)]
    public Unacceptable() : this(default(T) is { } empty ? empty : throw new UnmadeRefusalException(nameof(Unacceptable))) { }

    public object Content() => reason is { } given ? given : throw new UnmadeRefusalException(nameof(Unacceptable));

    public override string ToString() => $"{nameof(Unacceptable)} {{ {reason} }}";
}
