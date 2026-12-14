# Implementation

Apply [machine and case rules](machines.md) first. Read the current profile for PR handling and the selected tracker guide for branch names, commit references and closure. Write code to the [coding standards](../../CODING_STANDARDS.md).

## Steps

1. **Start on the user's command.** For `/implement` or `/implement-spec`, fetch the ticket or spec and state its title. A `ready-for-agent` status alone never starts work. For a small kit change requested directly, use the user's request as the review brief and skip ticket operations.

2. **Branch off `main`.** Fetch, then branch from the latest `origin/main`. For a ticket, use its tracker convention. For a full spec, use `spec-<feature>` as the integration branch. For untracked kit changes, use a descriptive branch and commit subject without an issue number. Follow the profile for draft PR timing. Run the [required checks](#checks) before the first change.

3. **Commit, then review against `main`.** Commit the changes for this task, then run `code-review` using `main` as the fixed point. Under `/implement-spec` this is its step 7.

4. **Fix and re-review.** Check every finding against the code. Fix each one you confirm; for each one you dismiss, note why. Commit the fixes, then review the places the fixes touched. Repeat until a re-review confirms nothing new. Keep a running list of findings and their outcomes: it goes into the pull request.

5. **Prepare one PR into `main`** for the ticket, whole spec or small kit change. Reuse an existing draft. Follow the tracker guide for closure. Use the `pr` skill to fill the [PR template](../../.github/pull_request_template.md) with check statuses and the commit they ran on, [agent behaviour results](#acceptance) for applicable kit changes, review findings, fixes and reasons for any dismissals. A draft may carry failing checks. Mark a PR ready only when every required check passes. After every change to the branch, update the body. Follow the profile to open the PR or hand it to the user.

6. **Hand over for [acceptance](#acceptance)**, then [merge](#merge) as the profile says.

7. **Verify, then clean up.** After the merge, fetch `origin` and confirm that `origin/main` contains the merge commit, `Test-Kit` passed on it and the tasks closed as the tracker guide describes. Only then remove worktrees created for this task and delete its local and remote branches. Preserve unrelated work. If anything does not match, keep the branches and worktrees and report the problem to the user.

## Checks

**Required checks** are [kit validation](validation.md) for any change plus, for an affected case, the checks in the `Verification` section of its `AGENTS.md`. Run them at each of these points.

| When | Why |
| --- | --- |
| At the start, before any change | Find failures that predate the work |
| Before each commit | Keep unchecked changes out of history |
| After merging a ticket into the integration branch, updating from `main` or resolving a conflict | Check the combined result |
| After fixes for review findings or user comments | Confirm the fix broke nothing |
| Before marking a PR ready or handing it to the user | Locally and in CI on the current commit |
| After the merge | `Test-Kit` on `main` |

Reuse a fresh passing result while the checked files stay unchanged. Edits to the PR body, comments and labels need no rerun.

Report every required check with one status and the commit it ran on. A missing result is never a pass.

| Status | When |
| --- | --- |
| `Пройдена` | Ran without errors. Warnings are allowed |
| `Ошибка` | Ran and found an error |
| `Неприменима` | The change does not touch the check's area. Give the reason |
| `Недоступна` | Could not run. Give the reason and what was done instead |
| `Отменена` | The run was interrupted. Give the reason |

- **Local check unavailable.** A passing CI run of the same command on the same commit replaces it. State the replacement in the PR.
- **Required CI unavailable or cancelled.** The merge stays blocked. Follow [main protection](main-protection.md#failures-and-changes).
- **Failure predates the work.** Fix it within the task when it belongs there. Otherwise show the start-of-work result as evidence, separately from new failures, and propose a separate fix. A failing required check still blocks the merge.
- **Suspected validator bug.** Confirm the bug first. Fix it together with a test that reproduces it. Agree a fix outside the task with the user separately.

## Acceptance

**Kit changes that affect agent behaviour.** Run each affected scenario in a fresh session of every supported client (currently Claude Code and Codex). File and metadata checks do not count as scenario runs. In the PR's «Проверки» table, report each client's scenarios separately, splitting rows by [check status](#checks) and commit actually tested. For each skipped scenario, give the status and reason and state that no session ran.

Involve the user at key stages, such as judging an interface, and at the end. Before acceptance, show what changed and why, how to verify it yourself, the check and review results, limitations and risks. For an interface change, add screenshots before and after.

The user comments in chat or on PR lines on GitHub. Reply where the comment was left, then handle it like a review finding in step 4: fix it when confirmed or explain the dismissal, rerun the checks and review the touched places. On GitHub, resolve a thread once its comment is fixed. Resolve a thread with a dismissed comment only after the user agrees. GitHub blocks the merge until every thread is resolved.

## Merge

**Consent** covers one PR at one head commit. Before asking, update the branch with `main`, wait for `Test-Kit` to pass on the resulting commit and update the PR body. Then name the PR number and the short commit hash. Any new commit on the branch voids the consent, including fixes, updates from `main` and conflict resolutions. Ask again for the new commit. The profile says who merges and how.

**Conflicts.** Resolve a conflict without a semantic fork yourself, such as independent additions side by side or formatting. Take a semantic conflict to the user with your recommendation. After resolving, rerun the checks and review the touched places.

## Decisions

When the work needs a new significant decision, one that the spec, tickets, glossary and ADRs leave open and the user would want a say in (a new dependency, behaviour the spec doesn't describe, a file format), stop and ask the user, with your recommendation. Implementation choices inside those bounds are yours.
