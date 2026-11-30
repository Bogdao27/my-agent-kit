# Agent Kit

This is my Agent Kit, a shared harness for any project. The root holds shared skills, settings and the development pipeline; `cases/` holds the cases, each with its own decisions and glossary. The current case lives in `cases/process-panel/`.

## User decisions

When you need the user's choice, ask through an interactive option window (`AskUserQuestion` in Claude Code). If no such tool is available, ask in text with numbered options.

## Shared skills

Skills live in `.agents/skills/`. Claude Code reads them through the `.claude/skills` junction, which Git ignores. In a fresh clone or worktree, create it from the repo root:

```
powershell -ExecutionPolicy Bypass -File scripts/link-skills.ps1
```

## Writing for agents

Create or edit any document for agents, including this repo's copies of skills, through the `writing-for-agents` skill: invoke it before the first change.

## Agent skills

### Issue tracker

Issues and specs live in this repo's GitHub Issues. See `docs/agents/issue-tracker.md`.

### Triage labels

The five default triage labels. See `docs/agents/triage-labels.md`.

### Domain docs

Multi-context: a root `GLOSSARY-MAP.md` points to a `GLOSSARY.md` in each case folder. See `docs/agents/domain.md`.
