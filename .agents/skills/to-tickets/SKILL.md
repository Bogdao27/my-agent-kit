---
name: to-tickets
description: Break a plan, spec, or the current conversation into a set of tracer-bullet tickets, each declaring its blocking edges, and publish them to the configured tracker once the user approves the breakdown.
disable-model-invocation: true
---

# To Tickets

Break a plan, spec, or conversation into a set of **tickets**: tracer-bullet vertical slices, each declaring the tickets that **block** it.

Find the issue tracker through the [tracker selection rules](../../../docs/agents/machines.md#trackers-and-shared-kit) and publish as the selected tracker guide describes. Take triage labels from [triage-labels.md](../../../docs/agents/triage-labels.md).

## Process

### 1. Gather context

Work from whatever is already in the conversation context. If the user passes a reference (a spec path, an issue number or URL) as an argument, fetch it and read its full body and comments.

### 2. Explore the codebase (optional)

If you have not already explored the codebase, do so to understand the current state of the code. Follow [domain.md](../../../docs/agents/domain.md) for glossary vocabulary and ADRs in ticket titles and bodies.

Look for opportunities to prefactor the code to make the implementation easier. "Make the change easy, then make the easy change."

### 3. Draft vertical slices

Break the work into **tracer bullet** tickets.

<vertical-slice-rules>

- Each slice cuts a narrow but COMPLETE path through every layer (schema, API, UI, tests): vertical, NOT a horizontal slice of one layer
- A completed slice is demoable or verifiable on its own
- Each slice is sized to fit in a single fresh context window
- Any prefactoring should be done first

</vertical-slice-rules>

Give each ticket its **blocking edges**: the other tickets that must complete before it can start. A ticket with no blockers can start immediately.

**Plan for parallel work.** Tickets without an edge between them may run at the same time in separate worktrees, so cut slices that touch different places where the work allows. When two tickets would change the same lines, give one a blocking edge on the other, even if neither needs the other's behaviour: they then run one after another instead of colliding.

**Wide refactors are the exception to vertical slicing.** A **wide refactor** is one mechanical change (rename a column, retype a shared symbol) whose **blast radius** fans across the whole codebase, so a single edit breaks thousands of call sites at once and no vertical slice can land green. Sequence it as **expand–contract** instead of forcing it into a tracer bullet. First expand: add the new form beside the old so nothing breaks. Then migrate the call sites over in batches sized by blast radius (per package, per directory), each batch its own ticket blocked by the expand, keeping CI green batch to batch because the old form still exists. Finally contract: delete the old form once no caller remains, in a ticket blocked by every migrate batch. When even the batches can't stay green alone, keep the sequence but let them share an integration branch that all block a final integrate-and-verify ticket; green is promised only there.

### 4. Get the breakdown approved

Present the proposed breakdown as a numbered list. For each ticket, show:

- **Title**: short descriptive name
- **Result**: the end-to-end behaviour this ticket makes work
- **Blocked by**: which other tickets (if any) must complete first

Below the list, draw the dependency diagram: every ticket and every blocking edge, so the tickets that can run in parallel are visible at a glance.

Ask the user:

- Does the granularity feel right? (too coarse / too fine)
- Are the blocking edges correct: does each ticket only depend on tickets that genuinely gate it or share lines with it?
- Should any tickets be merged or split further?

Iterate until the user approves the breakdown. Publish nothing before that approval.

### 5. Publish the tickets to the configured tracker

Publish the approved tickets in Russian, as the selected tracker guide describes, in dependency order (blockers first) so each ticket's blocking edges can reference real identifiers. Use the tracker's native blocking relationship where it has one; otherwise fill the ticket's dependency field. If the source was an existing spec issue, make each ticket its child. Apply the `ready-for-agent` triage label unless instructed otherwise; the tickets are agent-grabbable by construction.

Leave the parent issue's body, labels and state as they are.

Each ticket carries the same fields in either tracker:

<ticket-template>

Родительская спецификация — <reference to the parent, if any>.

## Результат

The end-to-end behaviour this ticket makes work, from the user's perspective, not a layer-by-layer implementation list.

## Зависимости

A reference to each blocking ticket, or "Нет". Omit this section when blockers were set as native edges.

## Критерии приёмки

- [ ] Criterion 1
- [ ] Criterion 2

## Проверка

How to confirm the result: the tests or seams to use and any manual check beyond the [required checks](../../../docs/agents/implementation.md#checks).

## Ограничения

What this ticket must leave alone or must not decide, and anything the implementer has to respect. Omit when there is nothing to say.

</ticket-template>

For local tickets, follow the [local tracker guide](../../../docs/agents/issue-tracker-local.md). Start each ticket file with a `# <NN>: <Ticket title>` heading, then a `Status:` line and, when other tickets block it, a `Blocked by: NN, NN` line listing their numbers. Omit `## Зависимости` because `Blocked by:` already records the dependencies.

Describe behaviour and interfaces rather than file paths or code snippets: those go stale fast. Exception: if a prototype produced a snippet that encodes a decision more precisely than prose can (state machine, reducer, schema, type shape), inline it and note briefly that it came from a prototype. Trim to the decision-rich parts, not a working demo, just the important bits.
