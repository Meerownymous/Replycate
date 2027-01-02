# Replycate

Replycate has the answers that most use cases share, good and bad, as small objects for .NET. A use case returns them as
values, so its signature tells you everything that can happen. The package needs no other library.

```bash
dotnet add package Replycate
```

We pair it with [OneOf](https://github.com/mcintyre321/OneOf), which lets a method return one of several types.

## A whole program

A library lends a book, unless it has no such book or somebody else was faster:

```csharp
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
```

The program prints:

```text
Enjoy Emma.
Somebody else has Dune.
We have no Momo.
```

## The good answers

If a use case returns plain data, it needs no object of ours. These say more than the data alone:

| Answer | What it says | Example |
| --- | --- | --- |
| `Done` | The wish is fulfilled, and there is nothing to return | `new Done()` |
| `Created<T>` | The wish made something new, and `Content` is what the caller needs of it | `new Created<Guid>(postId)` |
| `Accepted<T>` | The wish is taken on and the work still runs, and `Content` is what the caller needs to ask for it | `new Accepted<Guid>(exportId)` |

## The refusals

The kind tells the caller what to do, and the content says what it is about.

| Refusal | What it says | Example |
| --- | --- | --- |
| `NoSuch` | Nothing has the name or the id in the wish | `new NoSuch<Guid>(postId)` |
| `Incomplete` | It is there but not complete yet, so the caller can try again later | `new Incomplete<Guid>(videoId)` |
| `Expired` | It was there or valid once, but no longer | `new Expired<Guid>(invitationId)` |
| `Unacceptable` | The wish breaks a rule, so the caller has to change it | `new Unacceptable("A post needs a text.")` |
| `Forbidden` | This person may not do it | `new Forbidden("Only the author may delete it.")` |
| `Conflict` | The wish no longer fits the data, for example because somebody else was faster | `new Conflict("The seat is taken.")` |
| `TooMany` | A limit is reached | `new TooMany("You can have three worlds.")` |
| `Unavailable` | Something that the wish needs doesn't answer, so the caller can try again later | `new Unavailable("The bank doesn't answer.")` |

Each kind takes a text, or a value or a record of your own, such as `new Unacceptable<Fault>(fault)`.

## Good to know

| If you | then |
| --- | --- |
| answer over HTTP with a refusal | send `Content()`, because the refusal itself becomes `{}` in JSON |
| compare two answers of the same kind | they are equal if their contents are equal |
| leave out the content | it doesn't compile. Only `new Conflict()` may go without a reason |
| ask `default(NoSuch)` for its content | it throws an `UnmadeRefusalException`, because nobody gave it one |
| need a kind that is not here | write your own. A refusal implements `IRefusal`, and a good answer needs no interface |
| also use `Microsoft.AspNetCore.Http.HttpResults` in a file | write `Replycate.Conflict`, because ASP.NET has a `Conflict`, a `Created<T>` and an `Accepted<T>` too |

## Where it is used

- [Eluvion](https://github.com/Meerownymous/Eluvion) builds use cases as chains of objects.
- [Apia](https://github.com/Meerownymous/Apia) stores the data of an app.
- [AspDeck](https://github.com/Meerownymous/AspDeck) builds a web app from objects.
