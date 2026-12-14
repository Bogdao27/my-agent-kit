# Main protection

One repository ruleset protects `main` against direct pushes, history rewrites and merges that skip the kit check. The intended rules are kept only as this text. The live API is the source of truth for what GitHub enforces. If it differs from this document, report the difference to the user.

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

`15368` is the GitHub Actions app, so only a `Test-Kit` result reported by Actions satisfies the check. The check comes from the [Kit workflow](../../.github/workflows/kit.yml), described in the [CI section of kit validation](validation.md#ci). Repository settings also disable Squash and Rebase, so the browser offers only Merge commit.

Consent to merge comes from the machine profile, which says who merges and when. The zero-approval rule only lets a PR pass without a GitHub review.

## Reading the live rules

These calls only read. `gh` fills `{owner}` and `{repo}` from the clone. Keep the path quoted in PowerShell.

```powershell
gh api 'repos/{owner}/{repo}/rulesets' --jq '.[] | {id, name, target, enforcement}'
gh api 'repos/{owner}/{repo}/rulesets/<id>'
gh api 'repos/{owner}/{repo}/rules/branches/main'
gh api 'repos/{owner}/{repo}' --jq '{allow_merge_commit, allow_squash_merge, allow_rebase_merge}'
```

The first lists rulesets and their ids. The second shows one ruleset in full, including `conditions`, `rules`, `bypass_actors` and `current_user_can_bypass`, which must be `never`. The third lists only the rules active on `main` and is empty while the ruleset is disabled. The fourth must show `true`, `false` and `false`.

GitHub adds `require_extra_approval_for_unattributed_changes: true` to the `pull_request` rule by default. It applies only to PRs Copilot opens under its own identity and has no effect with 0 required approvals, so treat it as expected, not as a difference to report.

## Failures and changes

Protection stays as it is until the user explicitly decides to change it. Change the ruleset, repository merge settings or the [Kit workflow](../../.github/workflows/kit.yml) only with the user's consent. The agent never weakens a rule, changes the required check or merges around the rules on its own initiative.

- **CI unavailable.** A missing or failed `Test-Kit` keeps the merge blocked. Rerunning the check changes no settings. If it still fails, report the blocked PR to the user. Disable protection temporarily only on the user's explicit decision, merge, then restore and verify as in the rollback.
- **Check rename.** Update the required context in the ruleset first, then merge the job rename in the workflow, this document and [validation.md](validation.md). The other order leaves PRs waiting for a check that never reports.
- **Rollback.** Disable the ruleset without deleting it, so its rules stay stored. A PUT with only `enforcement` leaves the other ruleset fields unchanged (verified on the live ruleset).

  ```powershell
  gh api -X PUT 'repos/{owner}/{repo}/rulesets/<id>' -f enforcement=disabled
  ```

  Restore it with `-f enforcement=active` in the same call. Then reread the ruleset and the rules for `main` and confirm every intended rule is back.
