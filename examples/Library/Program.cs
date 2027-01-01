using OneOf;
using Replycate;

var titleAsPresent = new Dictionary<string, bool>
{
    ["Emma"] = true,
    ["Dune"] = false
};

foreach (var title in new[] { "Emma", "Dune", "Momo" })
    Console.WriteLine(
        Lend(title)
            .Match(
                lent => $"Enjoy {lent.Title}.",
                missing => $"We have no {missing.Content()}.",
                conflict => $"{conflict.Content()}"
            )
    );

OneOf<Lent, NoSuch, Conflict> Lend(string title) =>
    titleAsPresent.TryGetValue(title, out var present)
        ? present
            ? new Lent(title)
            : new Conflict($"Somebody else has {title}.")
        : new NoSuch(title);

/// <summary>Book that left the library.</summary>
public sealed record Lent(string Title);
