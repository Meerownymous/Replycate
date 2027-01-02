# Replycate

The answers that most use cases share, good and bad, as small objects for .NET. [README.md](README.md) shows them.

## Rules

The general rules live in the maintainer's Home repo, which is private. Read the file for the task before the first line.

| File | What you find there |
| --- | --- |
| `AGENTS.md` | the language we talk and write in, and the rules for a comment |
| `docs/naming.md` | every name |
| `docs/csharp-design.md` | objects, interfaces, null, layout and tests |
| `docs/writing.md` | every text, from a doc comment to a pull request |
| `docs/workflow.md` | how we work on a change |
| `docs/dotnet-sandbox.md` | building and testing .NET in the agent sandbox |

[Snippers](https://github.com/Meerownymous/Snippers) checks the C# rules in the build. `scripts/prose-check` is a copy of
the one in the Home repo and checks the texts.

Two rules are only for this repo:

| Rule | Why |
| --- | --- |
| The package references no other package. The tests and the example may | every library can take it |
| An answer holds its content and does nothing else | what follows from it, such as an HTTP status, belongs to the library that answers |

### Exceptions of this repo

| Where | What is allowed | Why |
| --- | --- | --- |
| `SNIP4001_InterfaceNoun`, in `.editorconfig` | a class that implements `IRefusal` without that noun in its name | a refusal is named for its kind |
| `SNIP1008_EmptyObject`, in `.editorconfig` | `Done` without a content | its name says everything |
| `CS1591`, in `src/Replycate` and the tests | a member without a comment | the comment is on the interface |
| the refusals with a type parameter | `where T : notnull` | without it, `Content()` could return null |

### A new kind of answer

The collection grows. Add a refusal if two apps would refuse for the same reason. It needs these parts:

| What | Where |
| --- | --- |
| a `readonly struct` with a text and one with a type parameter | a file in `src/Replycate` |
| both forms in the tests | `MadeRefusals`, `UnmadeRefusals` and `RefusalTests` |
| a row that says when to take it | the table in `README.md` |
| its usual HTTP answer | AspDeck |

Add a good answer if it tells the caller more than the data alone. It is a record with a `Content` and without an interface. It needs a test, a
row in the table of the good answers and its usual HTTP answer in AspDeck.

## Publish

The maintainer tags a commit of `main` with the version, such as `0.1.0`, and pushes the tag. The job `publish` of
`ci-cd.yml` then pushes the package to NuGet.

The job needs no stored key, because nuget.org trusts it through a policy under Trusted Publishing:

| Setting | Value |
| --- | --- |
| Repository owner | `Meerownymous` |
| Repository | `Replycate` |
| Workflow file | `ci-cd.yml` |
| Secret `NUGET_USER` of the repository | the profile name of the nuget.org account that owns the policy |

## Agent skills

- Issues live as GitHub issues in `Meerownymous/Replycate`, see `docs/agents/issue-tracker.md`.
- The triage labels are the five canonical roles, see `docs/agents/triage-labels.md`.
- The decisions are in `docs/adr`, see `docs/agents/domain.md`.
