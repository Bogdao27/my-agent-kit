# HOME-PC

Use [GitHub Issues](../issue-tracker-github.md) through `gh` for specs and tickets. Leave `.scratch/` alone, including drafts and searches for review material. If `gh` fails, report what failed and continue only work independent of the unavailable operations. Keep the same tracker.

## Pull requests

Push the branch and use `gh` for PRs into `main`. For `/implement-spec`, open a draft after the first ticket merge, retain the closing references when updating the body and mark it ready after review. For a single ticket or a small kit change, open the PR after review. Give the user the PR link.

Merge only with this command, after [consent](../implementation.md#merge) for the PR and its head commit, under [main protection](../main-protection.md), never bypassing it with `--admin` or otherwise.

```powershell
gh pr merge <n> --merge --match-head-commit <sha>
```

If the branch is `BEHIND` `main`, update it with `gh pr update-branch <n>`. The update creates a new head commit, which needs [new consent](../implementation.md#merge). Follow [implementation.md](../implementation.md) for verification and cleanup.
