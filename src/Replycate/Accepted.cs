namespace Replycate;

/// <summary>Outcome of a wish whose work still runs, with what the caller needs to ask for it.</summary>
public sealed record Accepted<T>(T Content);
