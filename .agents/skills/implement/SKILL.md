---
name: implement
description: "Implement one ticket from its spec."
disable-model-invocation: true
---

Implement one ticket inside the process of [implementation.md](../../../docs/agents/implementation.md). It owns the branch, required checks, commits, review, PR and merge. This skill adds only the ticket's own steps: steps 1–3 below belong to its step 1, and step 4 is the work between its steps 2 and 3.

1. **Fetch the ticket and its spec** from the tracker chosen by the [tracker selection rules](../../../docs/agents/machines.md#trackers-and-shared-kit), as the selected tracker guide describes. State the ticket's title. If the reference is ambiguous, ask. Done when you hold the ticket and its parent spec, if it has one.

2. **Check dependencies.** Check the ticket's blockers as the tracker guide describes. If a blocker is still open, report it and stop. Done when every blocker is resolved.

3. **Define done.** Turn the ticket's acceptance criteria and verification section into a checklist of observable conditions. Done when every acceptance criterion maps to a check you can run or read.

4. **Build with `tdd`.** Call the Skill tool with `tdd`. Done when every item on the checklist holds and the required checks pass.
