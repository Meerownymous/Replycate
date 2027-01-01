namespace Replycate;

/// <summary>Exception for the content of a refusal that was never given one, such as an element of a new array.</summary>
public sealed class UnmadeRefusalException(string kind) : Exception($"This {kind} was never given a content.");
