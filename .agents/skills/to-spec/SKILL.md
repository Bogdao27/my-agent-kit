---
name: to-spec
description: "Turn the current conversation into a spec and publish it to the project issue tracker once the user approves the text: no interview, just synthesis of what you've already discussed."
disable-model-invocation: true
---

This skill takes the current conversation context and codebase understanding and produces a spec. Synthesize what you already know instead of interviewing the user: what the conversation settled stays settled.

Find the issue tracker through the [tracker selection rules](../../../docs/agents/machines.md#trackers-and-shared-kit) and publish as the selected tracker guide describes. Take triage labels from [triage-labels.md](../../../docs/agents/triage-labels.md).

## Process

1. Explore the repo to understand the current state of the codebase, if you haven't already. Follow [domain.md](../../../docs/agents/domain.md) for glossary vocabulary and ADRs.

2. Draft the spec in Russian from the template below, sized to the task. A small task gets a few lines per section and drops a section with nothing to say. Keep `Критерии приёмки` and `Проверка` in every spec.

3. Collect the open questions: anything the conversation left undecided that the spec needs. Keep them out of the draft and list them separately, each with your recommendation and what in the spec depends on it. Fold the user's answers into the draft.

4. Show the user the full final text. Publish only after the user approves it; after any change, show the changed text again.

5. Publish the approved text unchanged to the tracker. Apply the `ready-for-agent` triage label - no need for additional triage.

<spec-template>

## Проблема и цель

The problem the user faces, from the user's perspective, and the goal of the change.

## Ожидаемый результат

What is true once the work is done, from the user's perspective.

## Сценарии

A numbered list of the key cases the result must handle, one or two sentences each. Cover the main path and the cases where behaviour is easy to get wrong; skip variations that add nothing.

## Решения

The decisions made in the conversation. This can include:

- The modules that will be built/modified
- The interfaces of those modules that will be modified
- Technical clarifications from the developer
- Architectural decisions
- Schema changes
- API contracts
- Specific interactions

Describe modules and interfaces rather than file paths or code snippets: those go stale quickly.

Exception: if a prototype produced a snippet that encodes a decision more precisely than prose can (state machine, reducer, schema, type shape), inline it within the relevant decision and note briefly that it came from a prototype. Trim to the decision-rich parts, not a working demo, just the important bits.

## Критерии приёмки

- [ ] One checkable criterion per line.

## Проверка

How the result is verified:

- The seams where tests check the behaviour: prefer existing seams and the highest seam possible; the fewer seams, the better. Tests check external behaviour, not implementation details.
- Prior art for those tests in the codebase.
- Manual checks, if any. The [required checks](../../../docs/agents/implementation.md#checks) apply anyway, so name them only where the spec adds something.

## За рамками

What this spec deliberately leaves out.

</spec-template>
