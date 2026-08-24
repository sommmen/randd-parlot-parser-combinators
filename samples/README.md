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

# TODO
- Brainfuck parser (hello world) 'sample' for fun
- Add bigger parser samples, json, Gutenberg wp, the wp serilization format (replaces https://github.com/StringEpsilon/PhpSerializerNET), julia
  - For each of these lets define a grammar file in some standardized format to have an easy reference.
- Basecontroller/filtering sample?
- Add docs/samples from https://github.com/onlineplasticsgroup/opg-platform/compare/feature/gutenberg-parser?expand=1 (gutenberg parser)
  - Also see the grammar file/docs at https://developer.wordpress.org/block-editor/reference-guides/packages/packages-block-serialization-spec-parser/