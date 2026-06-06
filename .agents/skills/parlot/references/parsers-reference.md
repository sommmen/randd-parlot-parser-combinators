# Parlot Parser Catalog Reference

Use this file when you need a compact index of the parser families documented upstream.

Primary upstream source:
- https://github.com/sebastienros/parlot/blob/main/docs/parsers.md

Required Fluent API imports:

```csharp
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;
```

## Terms and Literals

Lowest-level tokens and token-like parsers.

- `WhiteSpace`
- `NonWhiteSpace`
- `Select`
- `Text`
- `Char`
- `Keyword`
- `Integer`
- `Decimal`
- `Number`
- `String`
- `Identifier`
- `Pattern`
- `AnyOf`
- `NoneOf`

## Combining Parsers

Use these to compose adjacent or alternative grammar elements.

- `Or`
- `And`
- `AndSkip`
- `SkipAnd`

## Cardinality Parsers

Use these for optional or repeated elements.

- `ZeroOrOne`
- `Optional`
- `ZeroOrMany`
- `OneOrMany`
- `Not`

## Coordination Parsers

Use these for separators, wrappers, whitespace policy, and recursion.

- `Separated`
- `Between`
- `SkipWhiteSpace`
- `WithWhiteSpaceParser`
- `WithComments`
- `Deferred`
- `Recursive`
- `Capture`

## Flow Parsers

Use these to transform output, attach validation, or add lookahead.

- `Then`
- `Else`
- `ThenElse`
- `ElseError`
- `Error`
- `When`
- `WhenFollowedBy`
- `WhenNotFollowedBy`
- `If` (deprecated upstream)
- `Switch`
- `Eof`
- `Discard` (obsolete upstream, prefer `Then`)
- `Lookup`

## Other Parsers

Catch-all helpers for fallback and scanning behavior.

- `AnyCharBefore`
- `Always`
- `Fail`
- `OneOf`

## Sample Mapping

Use the nearest upstream sample before designing from scratch.

- Calculator grammar and operator precedence:
  https://github.com/sebastienros/parlot/tree/main/src/Samples/Calc
- JSON parsing patterns:
  https://github.com/sebastienros/parlot/tree/main/src/Samples/Json
- SQL grammar patterns:
  https://github.com/sebastienros/parlot/tree/main/src/Samples/Sql