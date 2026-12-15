---
name: status
description: "Use only when the user asks for the current state of work, e.g. 'Where did we leave off?' Give a read-only progress report."
---

# Work status

Report in chat only. Leave files, branches, tracker items and PRs untouched. Use existing results without running checks, fetching Git refs or starting `resume`.

1. **Identify the work.** Resolve the current machine under [machine and case rules](../../../docs/agents/machines.md). Identify the scope (kit or case) from the request, conversation and checkout. For a case read its `AGENTS.md` and check its assignment. Use the current profile's permitted tools and the [original tracker](../../../docs/agents/machines.md#trackers-and-shared-kit) with its guide.

2. **Check the evidence** for that scope.
   - Inspect relevant worktrees, branches, commits and `git --no-optional-locks status --short --branch`. Include staged, unstaged and untracked changes and work still outside the integration branch or `main`.
   - Identify active tasks and their blockers from the conversation, spec and tickets. Compare tracker state with merged work, accounting for [dependencies within a spec](../implement-spec/SKILL.md#steps).
   - List open PRs with links and head commits. Report [CI results](../../../docs/agents/implementation.md#checks) for the revisions actually tested. Flag pending runs and results from older revisions.
   - For a case with an installation target, check the installed version there using the case's read-only procedure or installation evidence. A tag or published release alone cannot establish what is installed.

3. **Summarize where work stopped.** Name the machine and scope and cover each item above. Report absence only after a successful check of the relevant source. Identify missing access, incomplete or stale evidence and conflicting sources, and explain what remains unknown. End with one recommended next step and stop before taking it.
