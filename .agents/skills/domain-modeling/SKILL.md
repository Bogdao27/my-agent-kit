---
name: domain-modeling
description: Build and sharpen a project's domain model. Use when discussing codebase terminology, writing or editing a GLOSSARY.md, or recording or editing an ADR.
---

# Domain Modeling

Actively build and sharpen the project's domain model as you design. This is the *active* discipline: challenging terms, inventing edge-case scenarios, and writing the glossary and decisions down the moment the user agrees them. (Merely *reading* `GLOSSARY.md` for vocabulary is not this skill: that's a one-line habit any skill can do. This skill is for when you're changing the model, not just consuming it.)

## Where things go

| Document | Holds |
| --- | --- |
| Glossary | What the terms mean |
| ADR | Significant decisions and the reasons for them |
| Spec | Requirements |

Follow [domain.md](../../../docs/agents/domain.md) to find the glossaries and ADRs to read and to choose between the kit root and the case directory for each record. Edit a spec in its tracker, through the [tracker selection rules](../../../docs/agents/machines.md#trackers-and-shared-kit) and the selected tracker guide.

Ask if the scope is unclear. Create missing files and directories only when recording the first term or decision.

**Record only what the user agreed.** A term or decision you proposed and the user has not yet accepted stays in the chat.

## During the session

### Challenge against earlier decisions

When the user uses a term that conflicts with the existing language in the glossary, call it out immediately. "Your glossary defines 'cancellation' as X, but you seem to mean Y. Which is it?"

When a proposal contradicts an earlier decision in an ADR or a spec, show the user both, as [domain.md](../../../docs/agents/domain.md#flag-adr-conflicts) describes, and let them choose. The earlier decision stands until they do.

### Sharpen fuzzy language

When the user uses vague or overloaded terms, propose a precise canonical term. "You're saying 'account': do you mean the Customer or the User? Those are different things."

### Discuss concrete scenarios

When domain relationships are being discussed, stress-test them with specific scenarios. Invent scenarios that probe edge cases and force the user to be precise about the boundaries between concepts.

### Cross-reference with code

When the user states how something works, check whether the code agrees. If you find a contradiction, surface it: "Your code cancels entire Orders, but you just said partial cancellation is possible. Which is right?"

### Update the glossary inline

When the user agrees a term, update the glossary right there. Don't batch these up: capture them as they happen. Use the format in [GLOSSARY-FORMAT.md](./GLOSSARY-FORMAT.md).

The glossary holds meanings only: requirements go to the spec, decisions to an ADR and implementation details to the code.

### Offer ADRs sparingly

Offer an ADR only when all three are true:

1. **Hard to reverse**: the cost of changing your mind later is meaningful
2. **Surprising without context**: a future reader will wonder "why did they do it this way?"
3. **The result of a real trade-off**: there were genuine alternatives and you picked one for specific reasons

If any of the three is missing, skip the ADR. When you offer one, say in a sentence or two why it meets the three. Create it only after the user agrees, in the format in [ADR-FORMAT.md](./ADR-FORMAT.md).
