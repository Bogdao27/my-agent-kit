# Let the machine select the tracker and assign each case to one machine

HOME-PC uses GitHub Issues through `gh`, while TECH-OPR uses local files in `.scratch/` because it lacks `gh`. Each machine profile selects one tracker, and each new case takes the machine where it was created as its case machine. This keeps all specs and tickets for a case together while allowing either machine to host new cases.

## Considered options

- Selecting the tracker by current machine alone would split a case's history when work moves between machines.
- Selecting the tracker independently for each case would duplicate machine constraints and could require tools unavailable on the case machine.

## Consequences

- Resolve the Windows computer name to a machine profile. If the name is unknown, limit work to reading and discussion until the user identifies the machine and a profile is available.
- On a different machine, agents may read and discuss a case. Ask before changing its files, branches or tickets or deploying it. A kit-wide change may update case instructions from any known machine solely to reflect shared rules. This exception excludes case code, business rules, tickets and deployment.
- The kit itself has no case machine. Small kit changes can go straight to a pull request. For larger changes, use the machine where the work starts. Label kit issues `kit` on HOME-PC and store kit specs and tickets under `.scratch/<feature>/` on TECH-OPR.
- Existing kit work stays in its original tracker across machines. Never duplicate it. If that tracker is unavailable, report the limitation and continue only work that does not require tracker access. In particular, if `gh` fails on HOME-PC, do not fall back to `.scratch/`.
- Local tracking on TECH-OPR still permits Git pushes. The agent pushes the branch and supplies a compare link and pull request text. The user opens and merges the pull request in the browser. After the user reports the merge, the agent fetches and verifies the changes in `main` before cleaning up the worktree and branches.
