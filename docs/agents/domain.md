# Domain Docs

How the engineering skills should consume this repo's domain documentation when exploring the codebase.

## Before exploring, read these

- **[GLOSSARY-MAP.md](../../GLOSSARY-MAP.md)** points to the shared kit glossary and one glossary per case. Read each one relevant to the topic.
- **`docs/adr/`**: read system-wide ADRs that touch the area you're about to work in. Also check `cases/<case>/docs/adr/` for case-scoped decisions.

If any of these files don't exist, **proceed silently**. Don't flag their absence; don't suggest creating them upfront. The `/domain-modeling` skill (reached via `/grill-with-docs` and `/improve-codebase-architecture`) creates them lazily when terms or decisions actually get resolved.

## File structure

This repo is multi-context: each case has its own glossary. Cases live in `cases/`, the root holds `GLOSSARY-MAP.md`.

```
/
├── GLOSSARY-MAP.md                    ← map of glossaries
├── GLOSSARY.md                        ← shared kit vocabulary
├── docs/adr/                          ← system-wide decisions
└── cases/
    ├── <case-1>/
    │   ├── GLOSSARY.md
    │   └── docs/adr/                  ← case-specific decisions
    └── <case-2>/
        ├── GLOSSARY.md
        └── docs/adr/
```

## Use the glossary's vocabulary

When your output names a domain concept (in an issue title, a refactor proposal, a hypothesis, a test name), use the term as defined in the relevant case's `GLOSSARY.md`. Don't drift to synonyms the glossary explicitly avoids.

If the concept you need isn't in the glossary yet, that's a signal: either you're inventing language the project doesn't use (reconsider) or there's a real gap (note it for `/domain-modeling`).

## Flag ADR conflicts

If your output contradicts an existing ADR, surface it explicitly rather than silently overriding:

> _Contradicts ADR-0007 (event-sourced orders), but worth reopening because…_
