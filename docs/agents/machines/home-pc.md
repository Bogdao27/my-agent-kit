# HOME-PC

Use [GitHub Issues](../issue-tracker-github.md) through `gh` for specs and tickets. Leave `.scratch/` alone, including drafts and searches for review material. If `gh` fails, report what failed and continue only work independent of the unavailable operations. Keep the same tracker.

## Pull requests

Push the branch and use `gh` for PRs into `main`. For `/implement-spec`, open a draft after the first ticket merge, retain the closing references when updating the body and mark it ready after review. For a single ticket or a small kit change, open the PR after review. Give the user the PR link.

Wait for explicit approval of that specific PR before merging with `gh pr merge --merge`, the only method [main protection](../main-protection.md) allows. Merge only within those rules, without `--admin` or any other bypass. Change the ruleset, repository merge settings or the [Kit workflow](../../../.github/workflows/kit.yml) only with the user's consent. Follow [implementation.md](../implementation.md) for verification and cleanup.
