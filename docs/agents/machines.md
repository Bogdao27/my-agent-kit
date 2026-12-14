# Machines

At the start of each session, including new clones and worktrees, resolve the machine before choosing a tracker.

1. In [config/machines.json](../../config/machines.json), find exactly one entry under `machines` whose `computer_name` matches `$env:COMPUTERNAME` in full, ignoring case. Its key is the machine name.
2. Read `profile` from the repository root. Check that it describes that machine and links to the guide for its `tracker` (`github` or `local`). Follow the profile for tool restrictions and PR handling.

If the name is missing, unknown or ambiguous, the registry is invalid, the profile is unavailable or the settings conflict, explain the cause and ask for clarification. Until resolved, only read and discuss. Never infer the machine or tracker from available tools, files or the user name.

## Adding or renaming a machine

For an unknown computer, ask whether the machine is new or renamed. Propose a separate kit PR from a known machine. For a rename, update `computer_name` and keep the machine key. For a new machine, add one entry under a stable key and write its profile with tool restrictions, PR workflow and a link to the tracker guide. Keep computer names unique ignoring case.

## Cases

- For a new case on either machine, record `Case machine: <Machine>` in `cases/<case>/AGENTS.md` using the current machine key. Create `cases/<case>/GLOSSARY.md` for the case's vocabulary.
- For an existing case, compare its declared machine with the current one before creating a branch, editing files, working in the tracker or deploying. If the declaration is missing, unrecognised or different, read and discuss only. Ask the user before going further. Permission for a specific edit leaves the case machine and tracker unchanged.
- A shared kit change may update case instructions across machines only to reflect common rules. Case code, business rules, tickets and deployment stay subject to the case check.

## Trackers and shared kit

For new case work, use the case machine's registered tracker and linked guide. The kit has no case machine. Small kit edits can go directly to a PR without a ticket. Start larger changes in the current machine's registered tracker.

Keep ongoing work in its original tracker across sessions and machines. If the tracker is unknown, ask which one holds the work. If access is unavailable or restricted by the current profile, explain what is blocked and continue independent work only. Never copy tickets between trackers.

See [ADR-0001](../adr/0001-machine-selects-tracker.md) for the rationale.
