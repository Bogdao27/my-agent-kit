---
name: handoff
description: Compact the current conversation into a handoff document for another agent to pick up.
argument-hint: "What will the next session be used for?"
disable-model-invocation: true
---

Write a handoff document summarising the current conversation so a fresh agent can continue the work. Save it to `%TEMP%`, not the workspace, and tell the user the full path.

Start the document with the date and time you wrote it, and tell the next agent that every claim was true then but may have moved on: check any state (branches, PRs, issues) before acting on it.

Use these sections, in this order:

1. **Goal**: what the work is for, with a link to the spec or ticket.
2. **Current state**: where the work stands, including branch and worktree.
3. **Decisions**: what was agreed in the conversation and is recorded nowhere else.
4. **Open questions**: what is still undecided, and who decides it.
5. **Changes and checks**: what changed, with commits, and the checks run with their results.
6. **Next step**: the first thing the next agent should do, and which skills it should call the Skill tool for.
7. **Links**: specs, tickets, ADRs, PRs, commits and files the next agent needs.

Reference content already captured in other artifacts (specs, plans, ADRs, issues, commits, diffs) by path or URL instead of copying it.

Redact any sensitive information, such as API keys, passwords, or personally identifiable information.

The handoff file is the only thing this skill writes. Long-term memory, `AGENTS.md`, skills and `docs/` stay as they are: durable rules live there on their own, and none of them refers to a handoff. When the conversation produced a rule worth keeping, name it under **Open questions** for the user to record separately.

If the user passed arguments, treat them as a description of what the next session will focus on and tailor the doc accordingly.
