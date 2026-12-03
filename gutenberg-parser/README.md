# Gutenberg parser

A [Parlot](https://github.com/sebastienros/parlot) parser for the block
serialization format used by the WordPress block editor (Gutenberg), for
example:

```html
<!-- wp:heading {"level":3} -->
<h3 class="wp-block-heading">My Title</h3>
<!-- /wp:heading -->

<!-- wp:divi/placeholder /-->
```

This is the work that motivated this R&D repository. It started on the
`feature/gutenberg-parser` branch of `onlineplasticsgroup/opg-platform`
(September 2025 to June 2026) and was moved here when that branch was deleted.

Unlike the samples it is a small xUnit v3 project, because it is driven by tests.

## Run

```powershell
cd gutenberg-parser
dotnet test
```

## Layout

- `GutenbergParser.cs` - the parser and the `GutenbergParserBlock` result model.
- `Tests/GutenbergParserTests.cs` - behaviour tests for open, self-closing,
  attribute and multi-block input.
- `Data/TestData.cs` - a real kunststofplatenshop.nl blog post used as a
  larger fixture.

## Status

Works:

- Open blocks with inner HTML, with or without JSON attributes.
- Self-closing blocks, with or without JSON attributes.
- Block names with `/` and `-` (`acf/share-buttons`, `divi/placeholder`).
- Several consecutive blocks of the same kind.

- Mixed sequences of open and self-closing blocks, including the full
  kunststofplatenshop.nl blog post fixture. The self-closing parser refuses to
  scan past a `-->`, so it no longer swallows an open block and the next
  block's `/-->`.

Block attributes are a bounded JSON object: `{` up to the first `}` that is
followed, after optional whitespace, by the end of the comment (`-->` or `/-->`). Nested objects
and `-->` inside a string value work. Anything that is not a `{...}` object
before the comment end, such as `<!-- wp:paragraph not-json -->`, is rejected.

Open problems:

- Nested blocks are not parsed yet; `Children` is always empty. A `Deferred`
  parser was declared for this but never wired up
  ([#11](https://github.com/sommmen/randd-parlot-parser-combinators/issues/11)).

## Gaps against the specification grammar

Checked against the
[block serialization spec parser](https://developer.wordpress.org/block-editor/reference-guides/packages/packages-block-serialization-spec-parser/):

| Spec behaviour | This parser |
| --- | --- |
| Free-form HTML between and around blocks becomes `core/freeform` blocks. | Not supported. Leading whitespace is skipped; parsing stops at the first text that is not a block, and `TryParse` does not require the end of input, so everything after it is silently ignored. |
| A name without a namespace belongs to `core/` (`wp:paragraph` is `core/paragraph`). | Names are returned as written (`paragraph`). |
| Names are lowercase `[a-z][a-z0-9_-]*` with an optional `namespace/` prefix. | Any identifier with `/` and `-` is accepted, including uppercase. |
| Attributes are an optional JSON object. | Done; see above. Invalid JSON inside the braces throws from `JObject.Parse` rather than failing the parse. |
| Nested blocks, recursively. | Not supported; see the open problem above. |
| A closing delimiter must match its opening block. | Mismatches throw `InvalidOperationException` instead of failing the parse. |
The reference grammar is the official PEG:
https://developer.wordpress.org/block-editor/reference-guides/packages/packages-block-serialization-spec-parser/

Parlot is pinned to 1.4.2 (see `renovate.json`); 1.5 needs explicit type
arguments on one of the `Or` calls. Porting is tracked in
[#4](https://github.com/sommmen/randd-parlot-parser-combinators/issues/4).
