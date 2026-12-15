# GitHub Issues

Use `gh` inside the clone. Before the first write, check that `gh repo view --json nameWithOwner` identifies `Bogdao27/my-agent-kit`. Stop and report a different target. Use Russian for all human-facing text.

## Publish and fetch

- Give every issue one scope label. Use `kit` for shared work or `case:<case>` for a case, matching its directory name. Create a missing case label with `gh label create "case:<case>"` when setting up the case.
- Publish a spec as a parent issue with the additional `spec` label. For example, `gh issue create --label kit --label spec --title "<title>" --body "<body>"`.
- Publish each approved ticket in dependency order. Use `gh issue create --parent <spec> --label "<scope>" --label ready-for-agent --title "<title>" --body "<body>"`. Omit `--parent` for standalone issues. Use the appropriate [triage role](triage-labels.md) for incoming requests.
- Use native dependencies. Add `--blocked-by <number>,<number>` at creation or `gh issue edit <ticket> --add-blocked-by <blocker>` later. Link existing children with `gh issue edit <spec> --add-sub-issue <ticket>`. Use issue numbers throughout.
- Read `gh issue view <number> --json number,title,body,labels,comments,state,parent,subIssues,blockedBy` and fetch the parent spec when present. For a single ticket, wait for open blockers to close. For dependencies within one integration branch, use `/implement-spec` step 6. List work with `gh issue list --state open --label "<scope>"`.
- Use `gh issue comment <number> --body "<text>"` for discussion. Change roles with `gh issue edit <number> --remove-label <old> --add-label <new>`, keeping scope and spec labels. For a triage closure, comment first, then use `gh issue close <number>`.

PRs as a request surface: no. Issues and PRs share numbers. For an ambiguous reference check `gh pr view <number>` before treating it as an issue.

## Implementation

Branch as `issue-<N>-<slug>`. Start each commit subject with the relevant GitHub references, e.g. `#42 Проверить ссылки в документации` or `#42 #43 ...`. Use `git commit -m` so the leading `#` survives.

Include a separate `Closes #<N>` line in the PR body for each completed ticket. For a full spec PR include the parent as well. Keep issues open until merge into `main`. GitHub closes them on merge without a status commit.

## Wayfinding

For `/wayfinder`, use a parent issue labelled `wayfinder:map` and sub-issues labelled `wayfinder:<type>` (`research`, `prototype`, `grilling` or `task`). Create these labels on first use. Keep the scope label and use native dependencies. Take the first open, unassigned child in map order with no open blockers, then claim it with `gh issue edit <number> --add-assignee "@me"`. Comment the answer, close the child and append the gist and link to the map's decisions.
