---
name: grilling
description: Grill the user relentlessly on the decisions only they can make about a plan or idea. Use when the user wants to stress-test their thinking, or uses any 'grill' trigger phrases.
---

Interview the user relentlessly until you reach a shared understanding. Map this as a **design tree**: every decision branches into the decisions that hang off it.

## What the user decides

Put to the user only the _decisions_ that are theirs: goals, priorities, trade-offs and risks they would want a say in. Settle the rest yourself:

- **Facts** are your job. When a question needs a fact from the environment (files, tools, docs, the tracker), look it up, with a sub-agent in a fresh context window when the search is wide.
- **Implementation choices** inside the agreed bounds are yours, as [Decisions](../../../docs/agents/implementation.md#decisions) describes.

**Settled stays settled.** A decision the user agreed in this session, a spec, a ticket or an ADR is closed. Reopen it only when a new fact changes its basis: name the fact and ask once.

## Rounds

Work the tree one **section** at a time: a branch of related decisions, such as data, interface or rollout. Finish a section before opening the next.

The **frontier** is every decision in the current section whose prerequisites are already settled: the questions you can ask _now_ without guessing at answers you haven't heard yet. Each round, ask up to three related frontier questions, then wait for the user's answers. A question whose answer depends on another question still open belongs to a _later_ round.

Format a round like so:

```
❓ **Q1** - **<question title>**: <question body, with the options when there are several>

➡️ <your recommended answer>
<why: one or two sentences>
<consequences: what changes for the user with this answer, in plain words>
```

Word each question so "yes" accepts your recommended answer.

Each round reshapes the tree: settled decisions push the frontier outward and unblock questions that depended on them. Recompute the frontier and ask the next round. When the section's frontier is empty, sum up its agreed decisions in a few lines and move to the next section.

The session is done when every section's frontier is empty: every branch of the design tree visited, nothing left silently assumed. Act on the result only after the user confirms you have reached a shared understanding.
