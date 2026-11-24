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

Open problems:

- Attributes are still read as "any characters before `-->`" rather than as a
  bounded JSON object, so an attribute value containing `-->` would break. The
  branch's last commit was exploring `Between(Terms.Text("{"), ...)` for this;
  it did not compile, so the previous `AnyCharBefore` line is restored with a
  TODO.
- Nested blocks are not parsed yet; `Children` is always empty. A `Deferred`
  parser was declared for this but never wired up.

The reference grammar is the official PEG:
https://developer.wordpress.org/block-editor/reference-guides/packages/packages-block-serialization-spec-parser/

Parlot is pinned to 1.4.2 (see `renovate.json`); 1.5 needs explicit type
arguments on one of the `Or` calls. Porting is tracked in
[#4](https://github.com/sommmen/randd-parlot-parser-combinators/issues/4).
