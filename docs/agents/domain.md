# Domain Docs

## Before exploring code

1. Read [the kit glossary](../../GLOSSARY.md) and relevant decisions in [docs/adr/](../adr/).
2. For case work, identify the case by its directory under `cases/`. Also read `cases/<case>/GLOSSARY.md` and relevant decisions in `cases/<case>/docs/adr/`. Use only the cases in scope.

Skip missing glossaries and ADRs silently. A case exists even if its glossary is missing. When recording a term or decision with `/domain-modeling`, use the repository root for shared kit material and the case directory for case-specific material.

## Use the glossary's vocabulary

When your output names a domain concept (in an issue title, a refactor proposal, a hypothesis, a test name), use the term as defined in the relevant glossary. Don't drift to synonyms the glossary explicitly avoids.

If the concept you need isn't in the glossary yet, that's a signal: either you're inventing language the project doesn't use (reconsider) or there's a real gap (note it for `/domain-modeling`).

## Flag ADR conflicts

If your output contradicts an existing ADR, surface it explicitly rather than silently overriding:

> _Contradicts ADR-0007 (event-sourced orders), but worth reopening because…_
