# Gutenberg parser intent

- **Scope:** gutenberg-parser (`gutenberg-parser/`)
- **Inherits:** organization, randd-parlot-parser-combinators
- **Status:** active

## PAR-GUT-01 — Driven by tests

Parser behavior is specified by xUnit tests, including a real blog post as a larger fixture.

- **Strength:** SHOULD
- **Refines:** ORG-EVAL
- **Rationale:** A parser's correctness is shown by the inputs it handles, so tests double as its demonstration.

## PAR-GUT-02 — Gaps against the specification are documented

The parser is checked against the official WordPress block grammar and each behavior that differs is listed in its README.

- **Strength:** SHOULD
- **Refines:** ORG-OBS
- **Rationale:** The parser is partial by design, so a reader must see where it departs from the spec.

## PAR-GUT-03 — Malformed input fails the parse

Malformed block input is reported as a parse failure rather than thrown as an exception.

- **Strength:** SHOULD
- **Refines:** ORG-OBS-02
- **Rationale:** Callers of a combinator parser expect failure as a result they can inspect.
- **Status:** proposed
