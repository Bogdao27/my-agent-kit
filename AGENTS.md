This is my Agent Kit, a shared harness for any project. The root holds shared skills, settings and the development pipeline; cases/ holds the cases, each with its own decisions and glossary. The current case lives in `cases/naftifine-calculator/`. Read its `AGENTS.md` before working on the case: it holds the stack, the offline toolchain and the deploy rules.

## Language

The user speaks Russian and is addressed informally (ты). If the user writes in another language, reply in that language. Text has two audiences, and each gets its own language:

- **Russian, for people:** replies in chat, specs and issues in `.scratch/`, commit messages, pull request titles and bodies, and anything else posted to GitHub (issues, comments, reviews, release notes). When a skill's template has English headings, translate them.
- **English, for agents:** AGENTS.md and CLAUDE.md, skills, glossaries, ADRs, handoffs, code identifiers and comments, and folder names (`cases/`, not `кейсы/`).

## Working style

- Start with the answer or the result. Give only as much detail as the user needs to understand the conclusion. On "подробнее", answer in full.
- Discuss a "how" or "why" question without changing anything. Do a request within the scope it was given.
- In multi-stage work, report briefly: what you start with, what changed, how it ended.
- When you need a decision from the user, collect the questions at the end and explain what depends on each.

## Implementation

Before implementing a ticket or spec, read `docs/agents/implementation.md`: when to start, branches and commits, review, pull requests, merging.

## Agent skills

### Issue tracker

Issues and specs live locally in `.scratch/<feature>/`. See `docs/agents/issue-tracker.md`.

### Triage labels

Default five roles: needs-triage, needs-info, ready-for-agent, ready-for-human, wontfix. See `docs/agents/triage-labels.md`.

### Domain docs

Multi-context: each case has its own glossary at `cases/<case>/GLOSSARY.md`; the root `GLOSSARY-MAP.md` points to them. See `docs/agents/domain.md`.
