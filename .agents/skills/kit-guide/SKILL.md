---
name: kit-guide
description: "Suggest the next kit commands for the current machine, case and stage of work."
disable-model-invocation: true
---

# Kit guide

Answer "which command now?" with a short **route** through the kit's skills. You suggest; the user runs. This skill starts no other skill and changes no branch, tracker item or file.

Before describing a skill or suggesting to skip one, read its `SKILL.md`: the summaries below are for orientation only.

## Steps

1. **Locate the work.** Establish:
   - **Machine**: the key and tracker resolved at session start by [machines.md](../../../docs/agents/machines.md), and what its profile restricts, such as `gh` access or who opens the PR.
   - **Scope**: the kit itself or a case. For a case, its assignment under the [case rules](../../../docs/agents/machines.md#cases).
   - **Stage**: the last finished stage of the [route](#route), read from the conversation, the tracker (spec, tickets and their states) and Git (integration and ticket branches, a PR).

   Done when you can name the machine, the scope and the last finished stage, or have asked the user about the one the sources leave unclear or contradictory.

2. **Suggest the route.** List the commands from the next stage onward, in order. For each, give one line on what it produces and the approval it ends on. Include only [available](#availability) commands, mark the optional ones, and name a blocked command only together with what unblocks it. Done when the user knows the next command to type and nothing has been run.

## Route

The kit's path from an idea to merged work. The user approves each handover between stages.

1. **Clarify, as needed.** Skip what is already clear.
   - `research`: facts from primary sources, answered in chat by default.
   - `prototype`: throwaway code in a temp folder that settles a logic or UI question.
   - `grilling`: questions on the decisions only the user can make. `/grill-me` runs it as pure discussion; `/grill-with-docs` also records the agreed terms and decisions.
   - `/to-questionnaire`: questions for someone else when the answer is in their head.
   - `/wayfinder`: a map of decision tickets for an effort too large and unclear for one session. When the map clears, continue at stage 2.
2. **`/to-spec`** turns the discussion into a spec. Ends when the user approves the text; then it is published.
3. **`/to-tickets`** splits the spec into tickets with blocking edges. Ends when the user approves the breakdown; then they are published.
4. **`/implement`** builds one ticket; **`/implement-spec`** builds the whole spec on an integration branch with subagents and resumes an interrupted run. Both follow [implementation.md](../../../docs/agents/implementation.md) and build with `tdd`.
5. **Review.** `code-review` against `main`, inside step 4's process. Confirmed findings are fixed, dismissed ones explained.
6. **PR.** `pr` fills the PR template. The machine profile says who opens it.
7. **Acceptance and merge**, as [implementation.md](../../../docs/agents/implementation.md#acceptance) describes: the user accepts and consents to the merge.

A small kit change requested directly skips stages 2–3: the request is its own brief.

Stages 1–3 build on one another, so keep them in one session where possible. `/implement` and `/implement-spec` read their input from the tracker and start well in a fresh session.

## Other entry points

- **`/triage`**: incoming issues and requests that did not come from `/to-tickets`. Produces agent-ready issues for `/implement`.
- **`diagnosing-bugs`**: something is broken or slow. Ends at a report when only the cause was asked for.
- **`/improve-codebase-architecture`**: a survey of case code for improvements. A chosen idea enters the route at stage 1.

## Any time

- **`/retro`**: after a notable problem, review what in the instructions, checks or tools to change.
- **`/handoff`**: before moving the work to another session.
- **`/wait-what`**: a message did not land; get it again in plain words.
- **`/wizard`**: a PowerShell script for steps only the user can perform.
- **`/kit-guide`**: this route.
- **`codebase-design`**, **`domain-modeling`**, **`writing-for-agents`**: reference skills the agent applies on its own while designing modules, naming domain terms or editing instructions.

## Availability

- **Launch mode.** A command written with `/` runs only when the user types it or asks for it in words. The agent picks `research`, `prototype`, `grilling`, `code-review`, `pr`, `tdd`, `diagnosing-bugs` and the reference skills itself when the task needs them, so present those as steps the agent takes, which the user may also request.
- **Machine.** Follow the profile. When the tracker or `gh` is unavailable, name the commands that need it (`/to-spec`, `/to-tickets`, `/triage`, `/wayfinder`, `/implement`, `/implement-spec`) as blocked until access returns.
- **Case.** While a case's assignment is invalid or differs from the current machine without permission, suggest only reading and discussion, such as `research`, `/grill-me` and `/wait-what`.
- **Stage.** Each command needs its input: `/to-tickets` a spec or settled plan, `/implement` a ticket whose blockers are resolved, `/implement-spec` a spec with tickets. Suggest a finished stage again only when the user wants to redo it.
