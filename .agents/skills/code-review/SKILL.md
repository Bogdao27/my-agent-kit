---
name: code-review
description: "Review the changes since a fixed point (commit, branch, tag, or merge-base) along four axes, each in its own sub-agent: Requirements, Code quality, Reliability and Tests. Reports prioritised findings side by side. Use when the user wants to review a branch, a PR, work-in-progress changes, or asks to \"review since X\"."
---

Four-axis review of the changes since a fixed point the user supplies:

| Axis | Question |
| --- | --- |
| **Requirements** | Is what was agreed implemented, and nothing beyond it? |
| **Code quality** | Does the code follow the kit and case coding standards and stay clear of the smell baseline? |
| **Reliability** | Could it cause bugs, lose data or break existing behaviour? |
| **Tests** | Are the important scenarios covered? |

Each axis runs as its own **parallel sub-agent** so the axes don't pollute each other's context, then this skill aggregates their findings. Start every sub-agent with a fresh context window.

The review ends at the report. Fixes follow [implementation.md](../../../docs/agents/implementation.md) step 4, and only when the request includes them.

Find the issue tracker through the [tracker selection rules](../../../docs/agents/machines.md#trackers-and-shared-kit) and the selected tracker guide.

## Priorities

Every finding carries one priority. Report the Russian label to the user.

| Priority | Label | Meaning |
| --- | --- | --- |
| **Critical** | Критический | Possible data loss or a non-working result |
| **Significant** | Существенный | An implementation error or a broken requirement |
| **Minor** | Незначительный | A local shortcoming |
| **Recommendation** | Рекомендация | An optional improvement; it never blocks |

## Process

### 1. Pin the fixed point

Whatever the user said is the fixed point (a commit SHA, branch name, tag, `main`, `HEAD~5`, etc.). If they didn't specify one, ask for it.

The diff is `git diff --merge-base <fixed-point>` plus the untracked files (`git ls-files --others --exclude-standard`). List the commits with `git log <fixed-point>..HEAD --oneline`.

Before going further, confirm the fixed point resolves (`git rev-parse <fixed-point>`) and the diff is non-empty. A bad ref or empty diff should fail here, not inside four parallel sub-agents.

### 2. Identify the spec source

Look for the originating spec, in this order:

1. Issue references in the commit messages (`#123`, `Closes #45`, GitLab `!67`, etc.), fetched via the workflow in the tracker doc.
2. A path the user passed as an argument or, for a ticketless kit change, the user's explicit brief.
3. A matching spec in the configured tracker or under `docs/` or `specs/`. Search `.scratch/` only when using the local tracker.
4. If nothing is found, ask the user where the spec is. If they say there isn't one, the **Requirements** sub-agent will skip and report "no spec available".

### 3. Identify the standards sources

The standards are the [kit coding standards](../../../CODING_STANDARDS.md) plus, for each case the diff touches, `cases/<case>/CODING_STANDARDS.md` when it exists. Skip the rules that kit validation checks mechanically.

On top of the documented standards, the Code quality axis always carries the **smell baseline** below: a fixed set of Fowler code smells (_Refactoring_, ch.3). Two rules bind it:

- **The repo overrides.** A documented standard always wins; where it endorses something the baseline would flag, suppress the smell.
- **Always a judgement call.** Each smell is a labelled heuristic ("possible Feature Envy"), never a hard violation.

Each smell reads *what it is* → *how to fix*; match it against the diff:

- **Mysterious Name**: a function, variable, or type whose name doesn't reveal what it does or holds. → rename it; if no honest name comes, the design's murky.
- **Duplicated Code**: the same logic shape appears in more than one hunk or file in the change. → extract the shared shape, call it from both.
- **Feature Envy**: a method that reaches into another object's data more than its own. → move the method onto the data it envies.
- **Data Clumps**: the same few fields or params keep travelling together (a type wanting to be born). → bundle them into one type, pass that.
- **Primitive Obsession**: a primitive or string standing in for a domain concept that deserves its own type. → give the concept its own small type.
- **Repeated Switches**: the same `switch`/`if`-cascade on the same type recurs across the change. → replace with polymorphism, or one map both sites share.
- **Shotgun Surgery**: one logical change forces scattered edits across many files in the diff. → gather what changes together into one module.
- **Divergent Change**: one file or module is edited for several unrelated reasons. → split so each module changes for one reason.
- **Speculative Generality**: abstraction, parameters, or hooks added for needs the spec doesn't have. → delete it; inline back until a real need shows.
- **Message Chains**: long `a.b().c().d()` navigation the caller shouldn't depend on. → hide the walk behind one method on the first object.
- **Middle Man**: a class or function that mostly just delegates onward. → cut it, call the real target direct.
- **Refused Bequest**: a subclass or implementer that ignores or overrides most of what it inherits. → drop the inheritance, use composition.

### 4. Spawn the four sub-agents in parallel

Issue all four sub-agent calls together, in the foreground, and aggregate the reports they return. Every prompt includes:

- Both diff commands and the commit list.
- The axis brief below.
- The [Priorities](#priorities) table pasted in full, with the instruction: "Give every finding a priority, its file and hunk, and a quote. Under 400 words."

| Axis | Extra input | Brief |
| --- | --- | --- |
| **Requirements** | The path or fetched contents of the spec | "Report (a) requirements that are missing or partial; (b) behaviour that wasn't asked for; (c) requirements that look implemented but where the implementation looks wrong. Quote the spec line for each finding." |
| **Code quality** | The standards files from step 3, **plus the smell baseline** pasted in full | "Report every place the diff breaks a documented standard, citing the file and rule, and every baseline smell you spot, naming it. Documented-standard breaches can be hard; baseline smells are always judgement calls, and a documented standard overrides the baseline." |
| **Reliability** | — | "Report possible bugs, data loss, and breaks in existing behaviour, including callers and documents the change affects outside the diff." |
| **Tests** | The required checks of [implementation.md](../../../docs/agents/implementation.md#checks) | "Report important scenarios without a test or check. For a documentation-only change, the required checks stand in for tests." |

If the spec is missing, skip the Requirements sub-agent and note this in the final report.

### 5. Aggregate

Present the four reports under `## Requirements`, `## Code quality`, `## Reliability` and `## Tests` headings, verbatim or lightly cleaned, with headings in the user's language. Keep each axis's findings in its own section and in its own order: a change can pass one axis and fail another, and merging them lets one mask the other.

End with a one-line summary: finding counts by priority for each axis, and the worst finding _within each axis_ (if any).
