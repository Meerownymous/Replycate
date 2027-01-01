# The refusals are a package of their own

## Decision

The refusals that most use cases share are in the package Replycate. It contains `IRefusal`, `NoSuch`, `Incomplete`,
`Unacceptable`, `Forbidden` and `Conflict`, and references no other package.

## Why

Eluvion, Apia and AspDeck all need the same answers. If each library has its own, an app has two types called `Conflict`
and has to translate one into the other.

## Consequences

- Eluvion, Apia and AspDeck reference Replycate.
- A refusal is a struct with a content. It knows no HTTP status, because AspDeck decides that.
- A library can return a refusal to an app that uses none of our other libraries.

## Rejected

- The refusals stay in Eluvion: Apia would reference Eluvion and Tonga for two small types.
- Records: their values would be public under a different name in each kind, so a library could not read them in one way.
- One class with a kind as an enum: the compiler could no longer check that the caller handles each case.
