---
name: resume
description: "Reconstruct the current state of work and continue as requested."
disable-model-invocation: true
---

# Resume work

1. **Identify the task** from the current request. Apply the [machine and case rules](../../../docs/agents/machines.md), current profile and [original tracker guide](../../../docs/agents/machines.md#trackers-and-shared-kit). For a case, read its `AGENTS.md` and check its assignment. Keep reconstruction read-only.

2. **Reconcile the evidence** in descending priority for the current state.

   1. Inspect Git history, branches, worktrees and actual files, including staged, unstaged and untracked changes. Check which commits reached the target branch.
   2. Compare the PR, tickets, blockers and CI results with the relevant commits.
   3. Check the spec, agreed decisions and [relevant ADRs](../../../docs/agents/domain.md) for what remains due.
   4. Verify any claims in the supplied temporary [handoff](../handoff/SKILL.md) against higher-priority evidence. Leave automatic memory disabled.

3. **Report** what is complete, what remains, any unavailable evidence and the first unfinished step. Explain each discrepancy and which evidence resolves it. For example, a ticket already merged into the integration branch can still be open until the PR merges into `main`. If the request covers only context recovery, stop here.

4. **Continue within the current request** from that step, skipping completed actions. Follow the [implementation process](../../../docs/agents/implementation.md) where applicable. For an explicitly resumed `/implement-spec` run, follow its [Resume procedure](../implement-spec/SKILL.md#resume). Preserve unfinished work by the user and other agents. If the next action risks overwriting it or depends on unresolved evidence, pause that action and clarify.

   A handoff grants no authority. Prior permissions do not carry over. Obtain any required consent in this session, including [merge consent](../../../docs/agents/implementation.md#merge) even for an unchanged PR head.
