---
name: release
description: "Propose and publish a case version, then check a separately approved installation."
disable-model-invocation: true
---

# Release a case

Version each case independently. The kit has no version. For a rehearsal use only isolated copies, simulated publication and a trial target. Label trial results throughout.

## GitHub release

1. **Identify the case.** Apply [machine and case rules](../../../docs/agents/machines.md), including the current profile and [tracker selection](../../../docs/agents/machines.md#trackers-and-shared-kit). Read the case's `AGENTS.md` and linked release and deployment instructions. Establish the repository, case and requested scope before proceeding.

2. **Propose a version.** Resolve the selected commit on updated `origin/main` to its full SHA. Find this case's preceding published release and compare its tagged commit with that SHA for changes affecting the case. For a first release use the case history through that commit. If the history is unavailable or ambiguous, resolve the gap with the user before treating this as a first release.

   Present the SHA, a version in `major.minor.patch` form, the proposed tag and Russian release notes describing the changes. Start stable releases at `1.0.0`. Follow case conventions and check for version and repository-wide tag collisions. Stop here for a proposal alone.

3. **Check readiness.** Verify the SHA belongs to `origin/main` and the release checkout is clean at that SHA, including staged and untracked files. Confirm the [required checks](../../../docs/agents/implementation.md#checks) for that revision, including CI and applicable case verification. Report results against the SHA. Stop on dirty files, a failed check or missing evidence. Preserve local changes.

4. **Publish only with explicit consent** for this case, version, tag, SHA and notes. Merge consent covers only the merge. Recheck readiness before writing. If the proposal changes, renew consent. Publish the GitHub release at the approved SHA using the profile's permitted tools. Never move a tag or overwrite a release. If publication requires the user, give them the approved details and wait for evidence. Verify the published version and tag target, then report the release link. Stop on any discrepancy.

## Working installation

1. **Ask separately** for permission to install that exact released version on the named target. Wait for explicit installation consent even if the user approved publication. Recheck the [case machine](../../../docs/agents/machines.md#cases), target, permitted installer and case prerequisites. For user-only deployment, leave all changes to the user. Run permitted read-only checks and ask the user only for evidence you cannot verify directly. Identify the currently installed version, if any, separately from the approved version.

2. **Protect the existing installation.** Before replacement verify current, recoverable backups of both the program and user data under the case rules. Record the locations. Confirm any absent source, such as a first install with no prior program. Stop if a required backup is missing or unverified.

3. **Verify the installation source.** Confirm that the selected package was built from the approved release SHA or, if the installer builds from source, that its checkout is clean at that exact SHA. Stop on any discrepancy.

   **Missing evidence.** Use this as your entire final reply in the user's language, requesting only what is missing.

   > Installation paused. Please send <package provenance or checkout status and full SHA>.

   Wait for verification before performing or describing any replacement steps, even conditionally.

4. **Install and verify.** Follow the case procedure for the approved release. Immediately before replacement, repeat the full source check. Stop if evidence is missing or the applicable check fails.

   - **Package.** Verify again that the selected package was built from the approved release SHA.
   - **Source build.** In the installer's checkout, rerun both commands. `git rev-parse HEAD` must return the full approved SHA and `git status --short --untracked-files=all` must succeed with no output. `git diff` alone is insufficient.

   For user-only deployment, include the same checks and stop condition immediately before replacement in the user's steps and wait for the outcome.

   Verify the installed version, operation and data preservation as the case requires. Report the target, backups, previous, approved and actually installed versions, checks and any unresolved failure. Leave automatic recovery to the installer. Restoring user data requires separate permission.
