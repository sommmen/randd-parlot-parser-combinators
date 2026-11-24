# Development

Work yet to be done in this repository. Keep this list current as work is
planned, started, and finished.

## Dependencies

Parlot pins in `samples/*.cs` are updated by Renovate; see
[docs/Renovate/Renovate.md](docs/Renovate/Renovate.md). It needs a
`RENOVATE_TOKEN` repository secret before the workflow can run.

## Todo

- [ ] Brainfuck parser (hello world) 'sample' for fun
- [ ] Add bigger parser samples: json, Gutenberg wp, the wp serialization format (replaces https://github.com/StringEpsilon/PhpSerializerNET), julia
  - [ ] For each of these, define a grammar file in some standardized format to have an easy reference.
- [ ] Basecontroller/filtering sample?
- [x] Move the Gutenberg parser from opg-platform `feature/gutenberg-parser` into `gutenberg-parser/`
  - [ ] Also see the grammar file/docs at https://developer.wordpress.org/block-editor/reference-guides/packages/packages-block-serialization-spec-parser/
- [ ] Gutenberg parser: bound block attributes to a JSON object instead of "anything before `-->`"
- [ ] Gutenberg parser: nested blocks
- [ ] Gutenberg parser: port to Parlot 1.5 ([#4](https://github.com/sommmen/randd-parlot-parser-combinators/issues/4))
