---
name: parlot
description: 'Use for Parlot parser combinator work in .NET: adding the Parlot NuGet package, building grammars with the Fluent API, choosing Terms vs Literals, handling recursion with Deferred or Recursive, customizing whitespace or comments, and finding the right upstream docs and samples.'
argument-hint: 'Describe the grammar, input examples, and whether you want Fluent API, parser catalog help, or sample-driven guidance.'
---

# Parlot

Use this skill when working with the Parlot NuGet package in C# or other .NET projects.

Official resources:
- NuGet package: https://www.nuget.org/packages/Parlot
- GitHub repository: https://github.com/sebastienros/parlot
- README and quickstart: https://github.com/sebastienros/parlot/tree/main
- Parser catalog: https://github.com/sebastienros/parlot/blob/main/docs/parsers.md
- Writing guidance: https://github.com/sebastienros/parlot/blob/main/docs/writing.md
- Samples: https://github.com/sebastienros/parlot/tree/main/src/Samples

## When to Use

- Add or explain the `Parlot` package in a .NET project.
- Build or refactor a parser using Parlot's Fluent API.
- Translate a grammar into parser combinators.
- Decide between `Terms` and `Literals`.
- Implement precedence, associativity, lookahead, recursion, separators, or custom whitespace/comment handling.
- Find the closest upstream Parlot sample before inventing a new pattern.
- Look up existing combinators before writing custom parser code.

## Working Rules

- Prefer the Fluent API unless the user explicitly asks for lower-level parser internals.
- Start from concrete grammar examples, not abstract parser theory.
- Reuse upstream Parlot naming and patterns when possible.
- Before inventing a custom parser, check whether an existing combinator already covers the case.
- When examples use `Terms`, remember they consume configured whitespace before the token. Use `Literals` when whitespace should not be skipped.
- For recursive grammars, reach first for `Deferred<T>()` or `Recursive<T>()`.
- When the grammar is stable and performance matters, mention that Fluent grammars can be compiled with `Compile()`.

## Quickstart Flow

1. Confirm the project is using .NET and can reference NuGet packages.
2. Add the package:

```bash
dotnet add package Parlot
```

3. Start the file with the imports used by Parlot's Fluent API:

```csharp
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;
```

4. Ask for or infer a tiny grammar first, using a few valid and invalid input examples.
5. Build the parser from the smallest tokens upward:
   - token parsers with `Terms` or `Literals`
   - composition with combinators like `And`, `Or`, `Between`, `Separated`
   - projection to domain objects with `Then`
   - recursion with `Deferred` or `Recursive` when needed
6. Finish with an end-of-input check when appropriate, usually `parser.Eof()`.
7. If the grammar will be reused heavily, note that `Compile()` can optimize the Fluent grammar.

## Default Implementation Pattern

Use this shape unless the user already has an established parser structure:

```csharp
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var expression = Deferred<int>();

var number = Terms.Integer();
var openParen = Terms.Char('(');
var closeParen = Terms.Char(')');

var grouped = Between(openParen, expression, closeParen);
var primary = number.Or(grouped);

expression.Parser = primary;

var parser = expression.Eof();
```

If precedence matters, follow the README's layered style:
- define the lowest-level primitives first
- define grouped or primary expressions next
- build unary operators above primary
- build multiplicative before additive
- assign the outer parser into the deferred root last

The upstream quickstart calculator sample is here:
- https://github.com/sebastienros/parlot/blob/main/src/Samples/Calc/FluentParser.cs

## Decision Guide

### Terms or Literals

- Use `Terms.*` when whitespace before tokens should be skipped automatically.
- Use `Literals.*` when matching must be exact at the current position.
- If comments or nonstandard separators behave like whitespace, adapt the grammar with `WithWhiteSpaceParser(...)` or `WithComments(...)`.

### Existing Combinator or Custom Logic

- Use token helpers first: `Text`, `Char`, `Keyword`, `Integer`, `Decimal`, `Number`, `String`, `Identifier`, `Pattern`, `AnyOf`, `NoneOf`.
- Use structure helpers next: `And`, `Or`, `AndSkip`, `SkipAnd`, `Between`, `Separated`, `ZeroOrMany`, `OneOrMany`, `Optional`.
- Use flow helpers for shaping and validation: `Then`, `Else`, `ThenElse`, `ElseError`, `When`, `WhenFollowedBy`, `WhenNotFollowedBy`, `Switch`, `Eof`.
- Only move to custom parser behavior after checking the parser catalog in [references/parsers-reference.md](./references/parsers-reference.md).

### Deferred or Recursive

- Use `Deferred<T>()` when several parsers need to refer to a parser that will be assigned later.
- Use `Recursive<T>(...)` for compact self-recursive definitions.
- Prefer `Deferred<T>()` when the grammar is easier to read in named stages.

## Procedure

1. Capture the grammar slice to implement.
   Ask for a few representative valid inputs, a few invalid inputs, and the expected result type.

2. Identify the token layer.
   Choose `Terms` or `Literals`, decide whether keywords, identifiers, numbers, strings, separators, or comments are involved, and map them to built-in combinators first.

3. Build the structural layer.
   Compose with `And`, `Or`, `Between`, `Separated`, `ZeroOrMany`, `OneOrMany`, or optional combinators instead of hand-rolling control flow.

4. Project to domain types.
   Use `Then(...)` to convert tuples or spans into AST nodes, DTOs, or simpler values.

5. Add recursion or precedence only where needed.
   Use `Deferred` or `Recursive` for cyclic grammar references. For operator grammars, define precedence levels from tightest to loosest or follow the calculator sample.

6. Add correctness checks.
   Use `Eof()` for full-input parsing. Add `ElseError(...)` when a clearer failure message is needed. Use lookahead helpers when the next token constrains validity.

7. Validate against examples.
   Verify that the parser accepts the valid inputs, rejects the invalid ones, and returns the intended shape.

8. Point to an upstream sample if the use case matches one.
   Available sample roots:
   - Calculator: https://github.com/sebastienros/parlot/tree/main/src/Samples/Calc
   - JSON: https://github.com/sebastienros/parlot/tree/main/src/Samples/Json
   - SQL: https://github.com/sebastienros/parlot/tree/main/src/Samples/Sql

## Completion Checks

- The answer includes `dotnet add package Parlot` when package setup is relevant.
- Fluent API examples include `using Parlot.Fluent;` and `using static Parlot.Fluent.Parsers;`.
- The solution uses built-in combinators before proposing custom parser machinery.
- Whitespace handling is explicit when token boundaries matter.
- Recursive grammars use `Deferred` or `Recursive` instead of circular variable hacks.
- Parser proposals are grounded in actual Parlot docs or upstream samples.

## References

- Parser catalog summary: [references/parsers-reference.md](./references/parsers-reference.md)
- Upstream parser catalog: https://github.com/sebastienros/parlot/blob/main/docs/parsers.md
- Upstream samples root: https://github.com/sebastienros/parlot/tree/main/src/Samples