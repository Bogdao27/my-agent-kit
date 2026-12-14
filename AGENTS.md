# Agent Kit

1. Read `$env:COMPUTERNAME` in PowerShell. Follow [machines.md](docs/agents/machines.md) to identify the machine in [the registry](config/machines.json) and read its profile. If the machine, registry or profile is missing, ambiguous or inconsistent, explain why and limit work to reading and discussion.

2. Follow the [case rules](docs/agents/machines.md#cases) for new and existing cases and shared kit changes. Before working on an existing case, read `cases/<case>/AGENTS.md` and compare `machine` in `cases/<case>/case.json` with the current machine key. If the assignment is invalid, ask for clarification. If the keys differ, ask permission for the specific action. In either case, explain the restriction and only read and discuss the case until resolved.

## Language

The user speaks Russian and is addressed informally (ты). If the user writes in another language, reply in that language. Text has two audiences, and each gets its own language:

- **Russian, for people:** replies in chat, specs and tickets in either tracker, commit messages, pull request titles and bodies, and anything else posted to GitHub (issues, comments, reviews, release notes). When a skill's template has English headings, translate them.
- **English, for agents:** AGENTS.md and CLAUDE.md, skills, glossaries, ADRs, handoffs, code identifiers and comments, and folder names.

## Working style

- Start with the answer or the result. Give only as much detail as the user needs to understand the conclusion. On "подробнее", answer in full.
- Discuss a "how" or "why" question without changing anything. Do a request within the scope it was given.
- In multi-stage work, report briefly: what you start with, what changed, how it ended.
- When you need a decision from the user, collect the questions at the end and explain what depends on each.

## Agent skills

- A skill, run automatically or by command, keeps the scope of the original request.
- An explicit request in words to run a skill counts as its command, where the client supports that.
- Kit documents write a skill's command as `/<name>`, the Claude Code form; in Codex the user types `$<name>`. Give the user commands in the form their client takes. To load a skill, use the client's own mechanism: the Skill tool in Claude Code, reading the skill's `SKILL.md` in Codex.
- Offer `wayfinder` for a large unclear task, `retro` after a notable problem and `handoff` before a session change. Run them only after the user confirms; if the client cannot start one, ask the user to type its command.
- Before exploring code or when a skill asks for `GLOSSARY.md`, follow [domain.md](docs/agents/domain.md) for kit and case glossaries and relevant ADRs.
- Before writing or editing instructions or skills, use [writing-for-agents](.agents/skills/writing-for-agents/SKILL.md).
- For specs and tickets, follow the [tracker selection rules](docs/agents/machines.md#trackers-and-shared-kit) and the selected tracker guide. Keep existing work in its original tracker. If unavailable, report the limitation and continue only independent work.
- When triaging issues, use the [current roles](docs/agents/triage-labels.md).
- Read [implementation.md](docs/agents/implementation.md) before implementing a ticket, spec or kit change, resuming a review, completing a PR or cleaning up after a merge.
