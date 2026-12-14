---
name: implement-spec
description: "Implement the result of /to-spec and /to-tickets in code."
disable-model-invocation: true
---

You have been provided a spec. This spec should have tickets associated with it, describing how to implement the spec.

Find the issue tracker through the [tracker selection rules](../../../docs/agents/machines.md#trackers-and-shared-kit) and the selected tracker guide. Follow [implementation.md](../../../docs/agents/implementation.md) for the integration branch, [required checks](../../../docs/agents/implementation.md#checks), the review loop, the PR, acceptance, merge and cleanup. This skill adds the orchestration of tickets and subagents.

The goal is the entire spec implemented on a single **integration branch**, with every ticket resolved the way the issue tracker closes work.

The tickets are not a list of steps. They are a **task graph** with blocking relationships between them. This means there is always a **frontier** of tickets which are ready to be grabbed. Tickets that change the same lines run one after another: treat their overlap as a blocker even when the tracker doesn't link them.

Delegate all hands-on work, including debugging and the short reviews, to subagents, each started with a fresh context window. Run at most 3 subagents at once, or the limit the user sets in the request.

Communication to and from subagents should be sparse. Communicate primarily through **context pointers**: to the spec, tickets, research notes, and previous commits. Don't duplicate information already available via pointers.

**Implementer subagents** should be run in the background where possible for maximum concurrency.

## Resume

If the integration branch already exists, rebuild the state before step 1:

- **Integration branch**: which tickets are merged, and whether the required checks pass on its tip.
- **Subagent worktrees and branches**: unmerged commits and uncommitted changes.
- **Tracker**: ticket states and any draft PR.

Continue from the last completed step. Merged tickets are done. Inspect each piece of unfinished subagent work and either hand it to a fresh implementer subagent to finish or report it to the user; remove it only after that check.

## Steps

1. Read the spec and tickets to understand the task graph.

2. (optional) Use an **exploration subagent** to conduct any exploration required by the tickets - relevant codebase files or external documentation. Ensure the exploration subagent can save files - it should save its markdown notes in a directory outside the repo, accessible by all future subagents. This lets **implementer subagents** focus on implementation rather than exploration.

3. Create the integration branch as [implementation.md](../../../docs/agents/implementation.md) step 2 describes. Follow the machine profile for whether and when to open a draft PR.

4. Use a fresh **implementer subagent** for each frontier ticket, each in its own worktree on its own branch. Each implementer subagent:
   - on a new ticket, resets its worktree onto the integration branch tip before starting, and confirms HEAD matches it;
   - on a ticket branch that already has work (review fixes in step 5, unfinished work from Resume), never resets: it merges the integration branch tip into the ticket branch instead, so the ticket's commits and uncommitted changes survive;
   - calls the Skill tool with `tdd` to build the ticket;
   - runs the [required checks](../../../docs/agents/implementation.md#checks) at each point listed there;
   - merges the integration branch tip into its own branch before reporting done.

5. Once an **implementer subagent** completes, run a **short review** of its ticket in a fresh subagent: the ticket branch's changes against the integration branch, checked against the ticket's requirements, reporting only Critical and Significant findings as [`code-review`](../code-review/SKILL.md#priorities) defines them. Fix confirmed findings on the ticket branch through an implementer subagent and record each dismissal with its reason. Then merge the ticket into the integration branch: do a fast-forward merge yourself, and give any other merge to a **merger subagent**. Run the required checks after each merge.

6. Recompute the **frontier** after each merge. Within this spec, a blocker is satisfied once its changes are merged into the integration branch, even while the ticket remains open. Check external blockers in the tracker. Start implementer subagents for newly available tickets.

7. Once all tickets are merged, run the **full review**: call the Skill tool with `code-review` against `main`, with the whole spec as the requirements. Handle its findings as [implementation.md](../../../docs/agents/implementation.md) step 4 describes, giving the fixes to a fresh **implementer subagent**: fix confirmed findings, explain dismissed ones. Run the required checks once the review loop ends.

8. Prepare the PR as [implementation.md](../../../docs/agents/implementation.md) step 5 and the machine profile describe. The review report, covering the short reviews and the full review, lives in the PR body only.

9. Follow [implementation.md](../../../docs/agents/implementation.md) for acceptance, merge, verification and cleanup, including all subagent worktrees.
