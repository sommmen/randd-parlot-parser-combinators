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
- [ ] Add docs/samples from https://github.com/onlineplasticsgroup/opg-platform/compare/feature/gutenberg-parser?expand=1 (gutenberg parser)
  - [ ] Also see the grammar file/docs at https://developer.wordpress.org/block-editor/reference-guides/packages/packages-block-serialization-spec-parser/
