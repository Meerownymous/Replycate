# The common answers are a package of their own

## Decision

The answers that most use cases share are in the package Replycate, and it references no other package. A refusal, such as
`NoSuch`, implements `IRefusal`. A good answer, such as `Created<T>`, is a record without an interface.

## Why

Eluvion, Apia and AspDeck all need the same answers. If each library has its own, an app has two types called `Conflict`
and has to translate one into the other. A good answer has the same problem: without `Created<T>`, a use case can't say
that it made something new, and each web route has to say it.

## Consequences

- Eluvion, Apia and the package AspDeck.Eluvion reference Replycate. AspDeck itself doesn't.
- A refusal is a struct with a content. No answer knows an HTTP status, because AspDeck decides that.
- A library can return a refusal to an app that uses none of our other libraries.

## Rejected

- The refusals stay in Eluvion: Apia would reference Eluvion and Tonga for two small types.
- An interface for the good answers: nobody asks all of them the same question.
- Refusals as records: their values would be public under a different name in each kind, so a library could not read them in one way.
- One class with a kind as an enum: the compiler could no longer check that the caller handles each case.
