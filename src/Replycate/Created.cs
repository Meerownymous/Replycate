namespace Replycate;

/// <summary>Outcome of a wish that made something new, with what the caller needs of it.</summary>
public sealed record Created<T>(T Content);
