# Implementation

How a ticket (`/implement`) or a whole spec (`/implement-spec`) travels from the user's command to a merged pull request. The skills say how to build; this doc says how the work moves through git and GitHub. Tickets live in the local tracker (`docs/agents/issue-tracker.md`); a ticket's number is the `NN` in `.scratch/<feature>/issues/NN-<slug>.md`.

## Steps

1. **Start on the user's command.** The start signal is the user running `/implement` with a ticket number, or `/implement-spec` with a spec. A `ready-for-agent` status marks a ticket as startable, not started. Done when you have stated the ticket's or spec's title back to the user.

2. **Branch off `main`.** Fetch, then branch from the latest `origin/main`: `issue-NN-<slug>` for a ticket, `spec-<feature>` for a spec (this is `/implement-spec`'s integration branch). Every commit message opens with the number of the ticket it serves, in brackets: `[03] Печать листа навесок`; a commit serving several tickets lists them all: `[02, 03] ...`. Brackets, because GitHub links `#03` to its own issue #3.

3. **Commit, then review against `main`.** Commit everything so the tree is clean, then call the Skill tool with `code-review`, using `main` as the fixed point. Under `/implement-spec` this is its step 7.

4. **Fix and re-review.** Check every finding against the code. Fix each one you confirm; for each one you dismiss, note why. Commit the fixes, then review the places the fixes touched. Repeat until a re-review confirms nothing new. Keep a running list of findings and their outcomes: it goes into the pull request.

5. **Open the pull request** into `main`: one per ticket under `/implement`, one for the whole spec under `/implement-spec` (that skill's draft PR is this one). Its last commit sets each covered ticket's `Status:` line to `resolved`, so merging the PR closes them. Write the body with the `pr` skill (what changed, the evidence, the merge danger) and add a review section: what the reviews found, what was fixed, what was dismissed and why. Done when the user has the PR link. Without `gh`, push and give the user the compare link and the body instead.

6. **Merge on explicit approval.** Report the pull request and wait. Merge into `main` once the user explicitly approves that pull request; an approval covers only the PR it names. After the merge, confirm `main` holds the work, then delete your branches (local and remote) and every worktree you created.

## Decisions

When the work needs a new significant decision, one that the spec, tickets, glossary and ADRs leave open and the user would want a say in (a new dependency, behaviour the spec doesn't describe, a file format), stop and ask the user, with your recommendation. Implementation choices inside those bounds are yours.
