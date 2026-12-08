# randd-parlot-parser-combinators intent

- **Scope:** sommmen/randd-parlot-parser-combinators
- **Inherits:** [organization](https://github.com/sommmen/stallions/blob/main/intent/organization/INTENT.md)@aa10821c
- **Status:** active

Strategic intent for this repository. The organization intent applies unless an entry
here refines it or an accepted exception bends it. Feature intent lives in
[`intent/features/`](intent/features/). Managed with the `strategic-intent` skill.

## PAR-RND — An R&D repository, not a product

The repository is a learning and experimentation space whose samples and parser may change without notice and are not published as a package.

- **Strength:** SHOULD
- **Refines:** ORG-EVOL
- **Rationale:** Freedom to rewrite keeps the experiments honest and avoids compatibility work nobody depends on.
- **Details:** [README.md](README.md)

## PAR-TEACH — Teach parser combinators to working C# developers

The samples explain parser combinators to medium-to-senior C# developers, each building on the previous one from the basics up to real grammars.

- **Strength:** SHOULD
- **Refines:** ORG-EVAL-03
- **Rationale:** The repository exists to teach, so a sample that assumes the reader skipped a step defeats its purpose.
- **Details:** [samples/README.md](samples/README.md)

## PAR-FLUENT — Grammars are composable values

Parsers are written with the Parlot Fluent API as composable grammar values, not as hand-written recursive descent.

- **Strength:** SHOULD
- **Rationale:** Showing the combinator approach is the point of the repository.
- **Details:** [.agents/skills/parlot/SKILL.md](.agents/skills/parlot/SKILL.md)

## PAR-PIN — One Parlot version everywhere

Every sample pins the same Parlot version, and the pins change together.

- **Strength:** MUST
- **Rationale:** Samples that build on each other must not differ in API behavior between versions.
- **Details:** [AGENTS.md](AGENTS.md)
