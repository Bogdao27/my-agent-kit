# Machines

Match the Windows computer name (`$env:COMPUTERNAME`) exactly, ignoring case. Read the linked profile at the start of each session, including new clones and worktrees.

| COMPUTERNAME | Machine | Profile |
| --- | --- | --- |
| DESKTOP-8R9BCBV | HOME-PC | [home-pc.md](machines/home-pc.md) |
| TECH-OPR | TECH-OPR | [tech-opr.md](machines/tech-opr.md) |

If the name is missing or unknown, ask whether this is a renamed machine or a new one. Until identified and mapped, only read and discuss. Propose a separate kit PR from a known machine to update the mapping or add a profile. Never infer identity from the user name, available tools or checked-out files.

## Cases

- For a new case on either machine, record `Case machine: <Machine>` in `cases/<case>/AGENTS.md` using the current table's Machine column. Create `cases/<case>/GLOSSARY.md` for the case's vocabulary.
- For an existing case, compare its declared machine with the current one before creating a branch, editing files, working in the tracker or deploying. If the declaration is missing, unrecognised or different, read and discuss only. Ask the user before going further. Permission for a specific edit leaves the case machine and tracker unchanged.
- A shared kit change may update case instructions across machines only to reflect common rules. Case code, business rules, tickets and deployment stay subject to the case check.

## Shared kit

The kit has no case machine. Small edits can go directly to a PR without a ticket. Start larger changes in the current machine's tracker. Keep ongoing work in its original tracker across sessions and machines. If unavailable, explain what is blocked and continue independent work only. Never copy tickets between trackers.

See [ADR-0001](../adr/0001-machine-selects-tracker.md) for the rationale.
