# Parlot File-Based Samples

This repository teaches parser combinators to medium-to-senior C# developers using .NET 10 file-based programs and the Parlot Fluent API.

Why this format:
- each sample is one `.cs` file
- no `.csproj` is required
- NuGet dependencies are declared inline with `#:package`
- you can run each sample directly with `dotnet <file>.cs`

Primary references:
- .NET 10 file-based apps: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/file-based-programs
- Parlot NuGet package: https://www.nuget.org/packages/Parlot
- Parlot GitHub repository and README: https://github.com/sebastienros/parlot/tree/main
- Parlot parser catalog: https://github.com/sebastienros/parlot/blob/main/docs/parsers.md
- Parlot writing guidance: https://github.com/sebastienros/parlot/blob/main/docs/writing.md
- Parlot samples: https://github.com/sebastienros/parlot/tree/main/src/Samples

## Running The Samples

From the repository root, run any sample like this:

```powershell
dotnet .\samples\01-terms-vs-literals.cs
dotnet .\samples\02-separated-values.cs
dotnet .\samples\03-expression-parser.cs -- "1 + 2 * (3 - 1)"
dotnet .\samples\04-config-parser.cs
dotnet .\samples\05-lookahead-routing.cs
dotnet .\samples\06-ast-and-interpreter.cs -- "subtotal + tax * 2"
dotnet .\samples\07-elseerror-diagnostics.cs
dotnet .\samples\08-query-language.cs -- 'price >= 100 and (category == "books" or inStock == true)'
dotnet .\samples\09-json.cs
dotnet .\samples\10-php-serialize.cs
dotnet .\samples\11-julia-subset.cs
dotnet .\samples\12-filtering-base-controller.cs -- 'price >= 100 and name contains "o"'
dotnet .\samples\13-brainfuck.cs
```

The first run restores `Parlot` in a temporary build location created by the .NET host.

## Sample Sequence

1. `01-terms-vs-literals.cs`
   Learn the semantic difference between `Terms` and `Literals`, especially around leading whitespace.

2. `02-separated-values.cs`
   Build a comma-separated identifier parser using `Identifier`, `Separated`, `Then`, and `Eof`.

3. `03-expression-parser.cs`
   Implement a recursive expression grammar with precedence, grouping, and evaluation. This follows the same layered shape as Parlot's calculator sample.

4. `04-config-parser.cs`
   Parse a small config language with comments, assignments, booleans, strings, decimals, and repeated statements.

5. `05-lookahead-routing.cs`
   Use `WhenFollowedBy` and `WhenNotFollowedBy` to distinguish assignments from bare feature flags without consuming the separator too early.

6. `06-ast-and-interpreter.cs`
   Parse an expression into a small AST with literals and variables, then interpret that AST separately against a runtime environment.

7. `07-elseerror-diagnostics.cs`
   Use `ElseError(...)` to attach focused failure messages so parse errors are easier to explain and debug.

8. `08-query-language.cs`
   Build a small query language with comparisons, boolean operators, grouping, and runtime evaluation against a record.

9. `09-json.cs`
   Parse RFC 8259 JSON into a typed tree with `Deferred`, `Separated`, and `ZeroOrOne` for empty containers, then write it back out compactly and indented. Reference grammar: `grammars/json.ebnf`.

10. `10-php-serialize.cs`
   Parse the PHP `serialize()` format that WordPress stores in options and post meta. The length-prefixed strings use `Switch` to choose the body parser from the number just read, and array counts are validated after parsing. Reference grammar: `grammars/php-serialize.ebnf`.

11. `11-julia-subset.cs`
   Parse a Julia subset with functions, `if`/`else`, `while`, assignments, calls, and `#` comments, then interpret it. Reference grammar: `grammars/julia-subset.ebnf`.

12. `12-filtering-base-controller.cs`
   Put the query language behind a generic `FilterableController<T>` base class: the grammar builds a node tree, a binder checks it against an allow-list of fields and the entity's property types, and the result is an `Expression<Func<T, bool>>` applied to an `IQueryable<T>`. Bad filters become a 400 response with a specific message.

13. `13-brainfuck.cs`
   Parse Brainfuck with a recursive loop grammar, treat every non-command character as a comment through a custom whitespace parser, and run the Hello World program on a small interpreter.

## Reference Grammars

`grammars/` holds an EBNF file (ISO 14977 style) for each of the larger samples, so the grammar can be read without the combinator code:

- `grammars/json.ebnf`: JSON (RFC 8259)
- `grammars/php-serialize.ebnf`: the PHP `serialize()` format
- `grammars/julia-subset.ebnf`: the Julia subset in sample 11

## Teaching Focus

These samples assume the audience already knows C# well. The emphasis is on:
- modeling grammars as composable values
- choosing built-in combinators before writing custom parser logic
- understanding tokenization and whitespace policy as part of grammar design
- layering recursive grammars so precedence and associativity remain obvious
- projecting parse output into domain-oriented shapes early
- keeping parsing concerns separate from later interpretation when the grammar is only one stage in a larger pipeline

## Mapping To Upstream Parlot Material

- The calculator sample in `03-expression-parser.cs` is conceptually aligned with:
  https://github.com/sebastienros/parlot/blob/main/src/Samples/Calc/FluentParser.cs
- The config sample borrows the same combinator-first mindset used throughout the upstream JSON and SQL samples:
  https://github.com/sebastienros/parlot/tree/main/src/Samples/Json
  https://github.com/sebastienros/parlot/tree/main/src/Samples/Sql

When extending the repo, prefer checking the parser catalog first before adding custom parser machinery.

## Exercises

1. `01-terms-vs-literals.cs`
   Try replacing `Text("let")` with `Keyword("let")` and observe how the parser behaves for `letter`.
   Add one case where trailing whitespace is accepted by wrapping the token parser before `Eof()`.

2. `02-separated-values.cs`
   Extend the identifier list to accept semicolons as an alternative separator.
   Project the parsed identifiers into a domain type instead of a string array.

3. `03-expression-parser.cs`
   Add exponentiation with a tighter precedence than multiplication.
   Replace direct evaluation on the AST nodes with a separate interpreter function, then compare the design with sample 06.

4. `04-config-parser.cs`
   Add support for `null` or for array-like values such as `[1, 2, 3]`.
   Extend the custom whitespace parser to support `//` or `/* ... */` comments.

5. `05-lookahead-routing.cs`
   Add a third directive form such as `tag(name)` without breaking settings or bare flags.
   Change the grammar so flags must start with `--` and use lookahead to keep the branches distinct.

6. `06-ast-and-interpreter.cs`
   Add function-call syntax such as `max(subtotal, discount)` while keeping parsing separate from interpretation.
   Introduce a second interpreter that emits SQL fragments instead of computing numeric values.

7. `07-elseerror-diagnostics.cs`
   Add line and column context to the displayed diagnostics if you want a richer teaching example.
   Compare a version with and without `ElseError(...)` so the difference in failure clarity is obvious.

8. `08-query-language.cs`
   Add relational operators like `<` and `<=`, or a `contains` keyword for strings.
   Split parsing, binding, and evaluation into separate stages once the grammar starts growing.

9. `09-json.cs`
   Reject trailing commas explicitly with `ElseError(...)`, or add the `\uXXXX` surrogate-pair checks that RFC 8259 leaves to the application.

10. `10-php-serialize.cs`
   Add the `O:` object form, or count string lengths in UTF-8 bytes so non-ASCII input matches PHP.

11. `11-julia-subset.cs`
   Add array literals and indexing, or use a `;` or newline as the statement separator.

12. `12-filtering-base-controller.cs`
   Add a `sort` expression or a `startswith` operator to the filter grammar, or generate the allow-list from an attribute on the entity properties instead of overriding `FilterableFields`.

13. `13-brainfuck.cs`
   Add a `#` debug command that prints the tape, or fold runs of `+` and `-` into a single node while parsing.

## Where Next

- [Repository README](../README.md): what this repository is and the first command.
- [DEVELOPMENT.md](../DEVELOPMENT.md): setup, build and test commands, and contributing.
- [Gutenberg parser](../gutenberg-parser/README.md): the block parser built with the same API.
