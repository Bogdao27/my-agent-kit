---
name: kit-guide
description: "Suggest the next kit commands for the current machine, case and stage of work."
disable-model-invocation: true
---

# Kit guide

Answer "which command now?" with a short **route** through the kit's skills. Suggest commands only. Start no other skill and change no branch, tracker item or file.

Before describing a skill or suggesting to skip one, read its `SKILL.md`: the summaries below are for orientation only.

## Steps

1. **Locate the work.** Establish the user's goal and the following facts.
   - **Machine**: the key and tracker resolved at session start by [machines.md](../../../docs/agents/machines.md), and what its profile restricts, such as `gh` access or who opens the PR.
   - **Scope**: the kit itself, a new case or an existing case. For an existing case, check its instructions and [assignment](../../../docs/agents/machines.md#cases).
   - **Stage**: for ongoing work, identify the last finished step from the conversation, Git, the tracker and the PR where available.

   Ask only about gaps or contradictions that affect the recommendation.

2. **Suggest the route.** Match the goal to the [development stages](#route), [other entry points](#other-entry-points) or [any-time commands](#any-time). Lead with the next [available](#availability) command in the user's client. Include only relevant steps in order, one line each on the result and any approval needed. Mark optional steps and explain what would unblock any blocked command you mention. Stop at the recommendation.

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

- **`/add-machine`** registers or renames a machine from a known machine in a separate kit PR. A rename preserves the key and case assignments.
- **`/add-case`** creates a new case on the current machine and connects it to that machine's tracker. Application code needs a separate request.
- **`/triage`**: incoming issues and requests that did not come from `/to-tickets`. Produces agent-ready issues for `/implement`.
- **`diagnosing-bugs`**: something is broken or slow. Ends at a report when only the cause was asked for.
- **`/kit-audit`** reports prioritised findings on kit instructions, skills and workflows without making changes.
- **`/improve-codebase-architecture`**: a survey of case code for improvements. A chosen idea enters the route at stage 1.
- **`/release`** proposes a case version from `main`. Publishing it on GitHub and installing it each require separate consent beyond merge approval.
- **`/rollback`** restores the program from a backup after checking data compatibility and obtaining approval for the chosen version. Restoring user data requires separate consent.

## Any time

- **`status`** answers requests for the current state of work with a read-only report and a recommended next step.
- **`/resume`** reconciles actual work with any handoff and continues from the first unfinished step within the current request. Prior permissions do not carry over.
- **`/retro`**: after a notable problem, review what in the instructions, checks or tools to change.
- **`/handoff`**: before moving the work to another session.
- **`/wait-what`**: a message did not land; get it again in plain words.
- **`/wizard`**: a PowerShell script for steps only the user can perform.
- **`/kit-guide`**: this route.
- **`codebase-design`**, **`domain-modeling`**, **`writing-for-agents`**: reference skills the agent applies on its own while designing modules, naming domain terms or editing instructions.

## Availability

- **Launch mode.** Names prefixed with `/` here require an explicit request. Present unprefixed skills as steps the agent can select automatically for the stated purpose. For commands the user can type, follow the [client syntax](../../../AGENTS.md#agent-skills).
- **Local Claude Code terminal.** When suggesting `resume` or `status`, warn that the kit's `/resume` and `/status` [replace the built-in commands](https://code.claude.com/docs/en/skills). To reopen a previous conversation, suggest [`/continue`](https://code.claude.com/docs/en/commands).
- **Machine.** Check each step against the machine profile and the selected tracker guide. Block only steps that require an unavailable tool or tracker. Local tracking works without `gh`.
- **Case.** While a case's assignment is invalid or differs from the current machine without permission, suggest only reading and discussion. For installation or rollback, identify any steps the case reserves for the user.
- **Stage.** Each command needs its input: `/to-tickets` a spec or settled plan, `/implement` a ticket whose blockers are resolved, `/implement-spec` a spec with tickets. Suggest a finished stage again only when the user wants to redo it.
