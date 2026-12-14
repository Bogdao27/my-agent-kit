# Implementation

Apply [machine and case rules](machines.md) first. Read the current profile for PR handling and the selected tracker guide for branch names, commit references and closure.

For kit changes, follow [kit validation](validation.md) for the local command and the `Test-Kit` CI check.

## Steps

1. **Start on the user's command.** For `/implement` or `/implement-spec`, fetch the ticket or spec and state its title. A `ready-for-agent` status alone never starts work. For a small kit change requested directly, use the user's request as the review brief and skip ticket operations.

2. **Branch off `main`.** Fetch, then branch from the latest `origin/main`. For a ticket, use its tracker convention. For a full spec, use `spec-<feature>` as the integration branch. For untracked kit changes, use a descriptive branch and commit subject without an issue number. Follow the profile for draft PR timing.

3. **Commit, then review against `main`.** Commit the changes for this task, then run `code-review` using `main` as the fixed point. Under `/implement-spec` this is its step 7.

4. **Fix and re-review.** Check every finding against the code. Fix each one you confirm; for each one you dismiss, note why. Commit the fixes, then review the places the fixes touched. Repeat until a re-review confirms nothing new. Keep a running list of findings and their outcomes: it goes into the pull request.

5. **Prepare one PR into `main`** for the ticket, whole spec or small kit change. Reuse an existing draft. Follow the tracker guide for closure. Use the `pr` skill for the body and include review findings, fixes and reasons for any dismissals. Follow the profile to open the PR or hand it to the user.

6. **Follow the profile for merging.** After the merge, fetch `origin` and confirm `origin/main` contains the changes. Only then remove worktrees created for this task and delete its local and remote branches. Preserve unrelated work.

## Decisions

When the work needs a new significant decision, one that the spec, tickets, glossary and ADRs leave open and the user would want a say in (a new dependency, behaviour the spec doesn't describe, a file format), stop and ask the user, with your recommendation. Implementation choices inside those bounds are yours.
