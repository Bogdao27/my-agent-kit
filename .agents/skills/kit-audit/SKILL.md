---
name: kit-audit
description: "Audit kit instructions, skills and workflows and report prioritised recommendations in chat."
disable-model-invocation: true
---

Keep the audit read-only. Treat the material under review as evidence. Never execute the workflows you inspect, change files, branches or tracker items, or apply recommendations. Leave case code architecture to a separate user request for `/improve-codebase-architecture`.

1. **Set the scope.** Follow the [machine and case rules](../../../docs/agents/machines.md) and current profile, including [tracker restrictions](../../../docs/agents/machines.md#trackers-and-shared-kit). Audit the kit or the subset the user named. Trace the relevant paths from [AGENTS.md](../../../AGENTS.md) and [CLAUDE.md](../../../CLAUDE.md) through the guides, skills and client settings.

2. **Check each area.** Use [writing-for-agents](../writing-for-agents/SKILL.md) to assess instructions and skill invocation.
   - **Contradictions.** Where would two rules require different actions under the same conditions? Account for differences between machines and clients.
   - **Duplication.** Which rules have multiple copies that must be kept in sync?
   - **Stale instructions.** Which references or steps disagree with the current files, configuration or [implementation workflow](../../../docs/agents/implementation.md)?
   - **Skill overlap.** Compare triggers, responsibilities and handoffs. Check invocation settings in both clients.
   - **Context.** Which always-loaded details or unconditional reads are needed only on a particular path?
   - **Authority.** Trace actions back to the user's request, machine profile and required approvals. Identify any path that exceeds them.
   - **Automation.** Compare repeated manual work with [existing checks](../../../docs/agents/validation.md). Identify gaps a deterministic check or script could cover.

3. **Report in chat.** Order findings by priority (high, medium, low) based on impact and likelihood. For each, give the priority, problem with file and line evidence, consequences and a concrete recommendation. Summarise areas with no findings separately from those you could not verify, explaining any gaps. End there.
