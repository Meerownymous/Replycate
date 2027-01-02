# The common answers are a package of their own

## Decision

The answers that most use cases share are in the package Replycate, and it references no other package. A refusal, such as
`NoSuch`, implements `IRefusal`. A good answer, such as `Created<T>`, is a record without an interface.

## Why

If two libraries each bring their own answers, an app has two types called `Conflict` and has to translate one into the
other. A good answer has the same problem: without `Created<T>`, a use case can't say that it made something new, and
its caller has to know it.

## Consequences

- Replycate doesn't know who uses it.
- A refusal is a struct with a content. No answer knows an HTTP status, because whoever answers over HTTP decides that.
- A library can return a refusal to an app that uses no other library.

## Rejected

- The answers are part of a larger library: everyone who needs a `Conflict` would have to reference all of it.
- An interface for the good answers: nobody asks all of them the same question.
- Refusals as records: their values would be public under a different name in each kind, so a library could not read them in one way.
- One class with a kind as an enum: the compiler could no longer check that the caller handles each case.
