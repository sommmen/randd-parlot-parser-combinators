User: /create-skill create a skill file for using the parlot nuget package. mention the real document and github links.

Use information from the readmes online, like the quickstart:
https://github.com/sebastienros/parlot/tree/main
As a reference add the lists of parsers of https://github.com/sebastienros/parlot/blob/main/docs/parsers.md

Mention the samples over at https://github.com/sebastienros/parlot/tree/main/src/Samples

GitHub Copilot: I’m checking the local customization guidance and the repo layout first so I can place the skill in the right location and use the expected template.

Read [](file:///c%3A/Repos/randd-parlot-parser-combinators)

Read memory

I found an almost-empty repo root, so the next step is to load the customization instructions and identify the correct destination for a new skill file.

Searched for files matching `c:\Users\Gebruiker\AppData\Roaming\Code\User\prompts\**/*skills.md`, no matches

Searched for files matching `randd-parlot-parser-combinators` · `**/copilot-instructions.md`, no matches

Searched for files matching `randd-parlot-parser-combinators` · `**/SKILL.md`, no matches

Read skill [agent-customization](file:///c%3A/Users/Gebruiker/AppData/Local/Programs/Microsoft%20VS%20Code/6a44c352bd/resources/app/extensions/copilot/assets/prompts/skills/agent-customization/SKILL.md?vscodeLinkType%3Dskill)

The customization guide points to workspace skills under `.github/skills/<name>/`, and there isn’t an existing setup in this repo, so I’m pulling the skill template plus the Parlot docs I need before drafting the file.



Fetched 3 resources

Read skill `agent-customization`: [](file:///c%3A/Users/Gebruiker/AppData/Local/Programs/Microsoft%20VS%20Code/6a44c352bd/resources/app/extensions/copilot/assets/prompts/skills/agent-customization/references/skills.md)

Plan:
1. Draft a workspace skill under `.github/skills/parlot/SKILL.md` using the official skill frontmatter and structure.
2. Bake in the Parlot quickstart, parser categories, and sample pointers from the upstream docs so the skill is actionable without being bloated.
3. Validate the file placement and syntax, then summarize how to invoke it and what to refine next.

Created 3 todos

I have enough structure to write the skill, but I’m pulling one cleaner source for the quickstart text so the guidance matches Parlot’s current upstream examples rather than a scraped GitHub view.



Fetched 2 resources

I’m writing the skill as a project-scoped customization now, with a compact SKILL.md plus a one-level-deep reference file for the parser catalog so discovery stays fast.

Generating patch (265 lines) in [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot/SKILL.md), [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot/references/parsers-reference.md)


```

```

```

```
The first draft is in place. I’m validating the new skill files now for placement and obvious syntax issues before I tighten anything further.

Checked [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot/SKILL.md), [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot/references/parsers-reference.md), no problems found

Read [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot)

Read [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot/references)

Validation passed: the skill is in the expected parlot location and both markdown files are clean. I’m wrapping up with the invocation paths and the one remaining design choice that would most improve the skill.

Completed: *Draft Parlot skill file* (1/3)

Created a workspace-scoped Parlot skill at SKILL.md and a compact parser catalog at parsers-reference.md. The skill is Fluent-API-first, includes the real NuGet, GitHub, README, parser docs, writing docs, and sample links, and points users toward the upstream Calc, Json, and Sql samples before inventing new patterns.

Validation is clean: both files report no errors, and the skill is in the expected `.github/skills/<name>/` location.

Example prompts to try:
1. `/parlot Build a parser for comma-separated identifiers with optional whitespace and comments`
2. `/parlot Convert this arithmetic grammar into a Parlot Fluent API parser with precedence`
3. `/parlot Which built-in combinators should I use for quoted strings, identifiers, and recursive grouping?`

Natural follow-ups if you want to extend this:
1. Add a sample asset with a ready-to-paste Parlot AST skeleton.
2. Add a companion prompt for “generate a Parlot parser from EBNF-like grammar”.
3. Add repo instructions that prefer this skill whenever parser-combinator work mentions Parlot.

The main open design choice is whether you want this skill to stay opinionated around the Fluent API, or also explicitly guide users toward Parlot’s lower-level/raw APIs and compilation workflow.

Made changes.

User: move the skill file to .agents/skills

GitHub Copilot: I’m relocating the skill from the workspace .github path to the project `.agents` path now, keeping the same contents and then removing the old files.

Generating patch (267 lines) in [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot/SKILL.md), [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot/references/parsers-reference.md), [](file:///c%3A/Repos/randd-parlot-parser-combinators/.agents/skills/parlot/SKILL.md), [](file:///c%3A/Repos/randd-parlot-parser-combinators/.agents/skills/parlot/references/parsers-reference.md)


```

```

```

```
The files are moved. I’m doing one quick validation pass to confirm the new location is intact and the old location no longer contains the skill files.

Checked [](file:///c%3A/Repos/randd-parlot-parser-combinators/.agents/skills/parlot/SKILL.md), [](file:///c%3A/Repos/randd-parlot-parser-combinators/.agents/skills/parlot/references/parsers-reference.md), no problems found

Read [](file:///c%3A/Repos/randd-parlot-parser-combinators/.agents/skills/parlot)

Read [](file:///c%3A/Repos/randd-parlot-parser-combinators/.github/skills/parlot)

The skill now lives at SKILL.md, with its reference file at parsers-reference.md. I removed the old skill files from the .github location and validated the new files with no errors.

One detail remains: the old empty folder scaffold is still present under parlot because I only moved and deleted files. If you want, I can clean up the empty directories next with a filesystem command.

Made changes.