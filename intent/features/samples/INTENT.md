# Samples intent

- **Scope:** samples (`samples/`, including `samples/grammars/`)
- **Inherits:** organization, randd-parlot-parser-combinators
- **Status:** active

## PAR-SAM-01 — One file, one command

Each sample is a single `.cs` file with inline `#:package` dependencies and no `.csproj`, run with `dotnet <file>.cs`.

- **Strength:** SHOULD
- **Refines:** ORG-EVAL-02, ORG-OOB-01
- **Rationale:** A reader can copy or run one file with no project setup.

## PAR-SAM-02 — Larger samples have an EBNF reference

Each of the larger samples (JSON, PHP serialize, Julia subset) has an EBNF grammar under `samples/grammars/` next to it.

- **Strength:** SHOULD
- **Refines:** PAR-TEACH
- **Rationale:** The grammar written down shows what the combinator code is meant to express.
