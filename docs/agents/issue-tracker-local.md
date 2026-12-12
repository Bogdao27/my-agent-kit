# Issue tracker: Local Markdown

Store specs and tickets as versioned Markdown files in `.scratch/`, including work on the kit. Use a distinct feature slug for each effort.

## Conventions

- One feature per directory: `.scratch/<feature-slug>/`
- The spec is `.scratch/<feature-slug>/spec.md`
- Implementation issues are one file per ticket at `.scratch/<feature-slug>/issues/<NN>-<slug>.md`, numbered from `01`, never a single combined tickets file
- Triage state is recorded as a `Status:` line near the top of each issue file (see `triage-labels.md` for the role strings)
- Append comments and conversation history under `## Комментарии`

## When a skill says "publish to the issue tracker"

Create a new file under `.scratch/<feature-slug>/` (creating the directory if needed).

## When a skill says "fetch the relevant ticket"

Read the referenced file and its spec. Resolve a bare number within the feature only. Ask which feature if ambiguous. Check the ticket's `Blocked by` entries for resolved status. For dependencies within one integration branch, use `/implement-spec` step 6.

## Implementation

Use `issue-NN-<slug>` and prefix commits with `[03]` or `[02, 03]` for multiple tickets. Brackets keep local numbers distinct from GitHub references.

After review, make a final commit setting `Status: resolved` on covered tickets and on the spec when fully completed. Preserve Markdown formatting. Include these files in the same branch as the implementation. The user merges the PR as described in the machine profile.

## Wayfinding operations

Used by `/wayfinder`. The **map** is a file with one **child** file per ticket.

- **Map**: `.scratch/<effort>/map.md` (the Notes / Decisions-so-far / Fog body).
- **Child ticket**: `.scratch/<effort>/issues/NN-<slug>.md`, numbered from `01`, with the question in the body. A `Type:` line records the ticket type (`research`/`prototype`/`grilling`/`task`); a `Status:` line records `claimed`/`resolved`.
- **Blocking**: a `Blocked by: NN, NN` line near the top. A ticket is unblocked when every file it lists is `resolved`.
- **Frontier**: scan `.scratch/<effort>/issues/` for files that are open, unblocked, and unclaimed; first by number wins.
- **Claim**: set `Status: claimed` and save before any work.
- **Resolve**: append the answer under an `## Ответ` heading, set `Status: resolved`, then append a context pointer (gist + link) to the map's Decisions-so-far in `map.md`.
