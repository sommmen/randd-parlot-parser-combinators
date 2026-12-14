# randd-parlot-parser-combinators

Runnable .NET 10 samples that teach parser combinators with the [Parlot](https://github.com/sebastienros/parlot) Fluent API, plus a WordPress Gutenberg block parser built with it.

**Status:** R&D repository, not published as a package; samples and the parser may change without notice.

## Why

Aimed at medium-to-senior C# developers. Each of the 13 samples is one `.cs` file with no `.csproj`, run with `dotnet <file>.cs`, and builds on the previous one: from `Terms` versus `Literals` up to JSON, PHP `serialize()`, a Julia subset and Brainfuck. Instead of hand-written recursive descent, the grammar is a composable value.

## Quickstart

```powershell
git clone https://github.com/sommmen/randd-parlot-parser-combinators.git
cd randd-parlot-parser-combinators
dotnet .\samples\01-terms-vs-literals.cs
```

The first run restores Parlot. Expected output:

```text
Sample 01: Terms vs Literals

Terms skip configured whitespace before matching. Literals do not.

Terms.Text("let")            | input='let' | success=True  | value='let'
Literals.Text("let")         | input='let' | success=True  | value='let'

Terms.Text("let")            | input='·let' | success=True  | value='let'
Literals.Text("let")         | input='·let' | success=False | value='<parse failed>'

Terms.Text("let")            | input='\tlet' | success=True  | value='let'
Literals.Text("let")         | input='\tlet' | success=False | value='<parse failed>'

Terms.Text("let")            | input='··let··' | success=False | value='<parse failed>'
Literals.Text("let")         | input='··let··' | success=False | value='<parse failed>'

Rule of thumb:
- Use Terms when whitespace should be skipped before tokens.
- Use Literals when the parser must match exactly at the current position.
```

## Requirements

- .NET 10 SDK for the samples.
- The Gutenberg parser pins SDK 10.0.404 or a later 10.0 feature band in [gutenberg-parser/global.json](gutenberg-parser/global.json).

## Limitations

The Gutenberg parser does not implement the whole block grammar; the gaps are listed in [gutenberg-parser/README.md](gutenberg-parser/README.md#gaps-against-the-specification-grammar).

## Where next

- [samples/README.md](samples/README.md): the samples in order, how to run them and exercises.
- [gutenberg-parser/README.md](gutenberg-parser/README.md): the Gutenberg block parser that started this repository.
- [DEVELOPMENT.md](DEVELOPMENT.md): setup, build and test commands, branch ruleset and contributing.

## License

The source is licensed under [Apache-2.0](LICENSE). Official binaries are covered by the [Open Source Maintenance Fee EULA](OSMFEULA.txt).
