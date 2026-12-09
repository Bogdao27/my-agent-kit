This is my Agent Kit, a shared harness for any project. The root holds shared skills, settings and the development pipeline; cases/ holds the cases, each with its own decisions and glossary. The current case lives in `cases/naftifine-calculator/`. Read its `AGENTS.md` before working on the case: it holds the stack, the offline toolchain and the deploy rules.

## Language

The user speaks Russian: reply in Russian. Everything written for agents is in English: AGENTS.md and CLAUDE.md, skills, glossaries, ADRs, specs and issues, handoffs, code identifiers and comments, and folder names (`cases/`, not `кейсы/`).

## Agent skills

### Issue tracker

Issues and specs live locally in `.scratch/<feature>/`. See `docs/agents/issue-tracker.md`.

### Triage labels

Default five roles: needs-triage, needs-info, ready-for-agent, ready-for-human, wontfix. See `docs/agents/triage-labels.md`.

### Domain docs

Multi-context: each case has its own glossary at `cases/<case>/GLOSSARY.md`; the root `GLOSSARY-MAP.md` points to them. See `docs/agents/domain.md`.
