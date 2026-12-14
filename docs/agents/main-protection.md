# Main protection

One repository ruleset protects `main` against direct pushes, history rewrites and merges that skip the kit check. This text is the only description of the intended rules. The repository keeps no JSON copy. The live API is the source of truth for what GitHub enforces. If it differs from this document, report the difference to the user.

## Intended rules

The ruleset targets only `refs/heads/main` with enforcement `active` and an empty `bypass_actors` list, so even the repository admin has no bypass.

| Rule | API value |
| --- | --- |
| Changes only through a PR, 0 required approvals | `pull_request`, `required_approving_review_count: 0` |
| All conversations resolved | `pull_request`, `required_review_thread_resolution: true` |
| Merge commit only | `pull_request`, `allowed_merge_methods: ["merge"]` |
| Passing `Test-Kit` from GitHub Actions on an up-to-date branch | `required_status_checks` with context `Test-Kit`, `integration_id: 15368`, `strict_required_status_checks_policy: true` |
| No force pushes | `non_fast_forward` |
| No deletion | `deletion` |

Repository settings also disable Squash and Rebase, so the browser offers only Merge commit. The check comes from the [Kit workflow](validation.md#ci).

Zero approvals is not merging without consent. The machine profile says who merges and when.

## Reading the live rules

These calls only read.

```powershell
gh api repos/Bogdao27/my-agent-kit/rulesets --jq '.[] | {id, name, target, enforcement}'
gh api repos/Bogdao27/my-agent-kit/rulesets/<id>
gh api repos/Bogdao27/my-agent-kit/rules/branches/main
gh api repos/Bogdao27/my-agent-kit --jq '{allow_merge_commit, allow_squash_merge, allow_rebase_merge}'
```

The first lists rulesets and their ids. The second shows one ruleset in full, including `conditions`, `rules`, `bypass_actors` and `current_user_can_bypass`, which must be `never`. The third lists only the rules active on `main` and is empty while the ruleset is disabled. The fourth must show `true`, `false` and `false`.

## Failures and changes

Protection stays as it is until the user explicitly decides to change it. The agent never weakens a rule, changes the required check or merges around the rules on its own initiative.

- **CI unavailable.** A missing or failed `Test-Kit` keeps the merge blocked. Rerunning the check changes no settings. If it still fails, report the blocked PR to the user. Disable protection temporarily only on the user's explicit decision, merge, then restore and verify as in the rollback.
- **Check rename.** Update the required context in the ruleset first, then merge the job rename in the workflow, this document and [validation.md](validation.md). The other order leaves PRs waiting for a check that never reports.
- **Rollback.** Disable the ruleset without deleting it, so its rules stay stored.

  ```powershell
  gh api -X PUT repos/Bogdao27/my-agent-kit/rulesets/<id> -f enforcement=disabled
  ```

  Restore it with `-f enforcement=active` in the same call. Then reread the ruleset and the rules for `main` and confirm every intended rule is back.
