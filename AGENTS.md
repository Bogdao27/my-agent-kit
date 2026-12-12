# Agent Kit

First, read `$env:COMPUTERNAME` in PowerShell, look it up in [machines.md](docs/agents/machines.md) and read the matching profile. If unknown, ask the user to identify the machine and limit work to reading and discussion.

The root holds shared skills, settings and the development workflow. Before working on a case, read `cases/<case>/AGENTS.md` and check its `Case machine` against the profile. Follow [machines.md](docs/agents/machines.md) for new cases, mismatches and shared kit changes.

## Language

The user speaks Russian and is addressed informally (ты). If the user writes in another language, reply in that language. Text has two audiences, and each gets its own language:

- **Russian, for people:** replies in chat, specs and tickets in either tracker, commit messages, pull request titles and bodies, and anything else posted to GitHub (issues, comments, reviews, release notes). When a skill's template has English headings, translate them.
- **English, for agents:** AGENTS.md and CLAUDE.md, skills, glossaries, ADRs, handoffs, code identifiers and comments, and folder names (`cases/`, not `кейсы/`).

## Working style

- Start with the answer or the result. Give only as much detail as the user needs to understand the conclusion. On "подробнее", answer in full.
- Discuss a "how" or "why" question without changing anything. Do a request within the scope it was given.
- In multi-stage work, report briefly: what you start with, what changed, how it ended.
- When you need a decision from the user, collect the questions at the end and explain what depends on each.

## Implementation

Before implementing a ticket, a spec or a kit change, read [implementation.md](docs/agents/implementation.md) for branches, commits, review, pull requests and merging.

## Agent skills

### Issue tracker

For any skill that reads or writes specs or tickets, follow the tracker guide linked from the machine profile. Existing work keeps its original tracker.

### Triage labels

Default five roles: needs-triage, needs-info, ready-for-agent, ready-for-human, wontfix. See `docs/agents/triage-labels.md`.

### Domain docs

Use [GLOSSARY-MAP.md](GLOSSARY-MAP.md) for kit and case vocabulary. See [domain.md](docs/agents/domain.md) for glossaries and ADRs.
