# Agent Kit

First, read `$env:COMPUTERNAME` in PowerShell. Follow [machines.md](docs/agents/machines.md) to identify the machine in [the registry](config/machines.json) and read its profile. If the machine or profile is missing, ambiguous or inconsistent, explain why and limit work to reading and discussion.

The root holds shared skills, settings and the development workflow. Before working on an existing case, read `cases/<case>/AGENTS.md` and compare `machine` in `cases/<case>/case.json` with the current machine key. Follow the [case rules](docs/agents/machines.md#cases) for new cases, invalid assignments, mismatches and shared kit changes.

## Language

The user speaks Russian and is addressed informally (ты). If the user writes in another language, reply in that language. Text has two audiences, and each gets its own language:

- **Russian, for people:** replies in chat, specs and tickets in either tracker, commit messages, pull request titles and bodies, and anything else posted to GitHub (issues, comments, reviews, release notes). When a skill's template has English headings, translate them.
- **English, for agents:** AGENTS.md and CLAUDE.md, skills, glossaries, ADRs, handoffs, code identifiers and comments, and folder names.

## Working style

- Start with the answer or the result. Give only as much detail as the user needs to understand the conclusion. On "подробнее", answer in full.
- Discuss a "how" or "why" question without changing anything. Do a request within the scope it was given.
- In multi-stage work, report briefly: what you start with, what changed, how it ended.
- When you need a decision from the user, collect the questions at the end and explain what depends on each.

## Implementation

Before implementing a ticket, a spec or a kit change, read [implementation.md](docs/agents/implementation.md) for branches, commits, review, pull requests and merging.

## Agent skills

### Issue tracker

For specs and tickets, follow the [tracker selection rules](docs/agents/machines.md#trackers-and-shared-kit) and the selected tracker guide. Existing work keeps its original tracker.

### Triage labels

Default five roles: needs-triage, needs-info, ready-for-agent, ready-for-human, wontfix. See `docs/agents/triage-labels.md`.

### Domain docs

Before exploring code, follow [domain.md](docs/agents/domain.md) to read the kit glossary, the current case's glossary when applicable, and relevant ADRs.
