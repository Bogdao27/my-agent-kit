# TECH-OPR

Use the [local Markdown tracker](../issue-tracker-local.md) for specs and tickets. Git pushes work here. The GitHub CLI is unavailable.

## Pull requests

Skip draft PR creation, including under `/implement-spec`. After review and the local status commit for tracked work, push the branch. Give the user a compare link (`https://github.com/Bogdao27/my-agent-kit/compare/main...<branch>?expand=1`), a Russian title and the complete PR body. In that body, report `Test-Kit` as `Недоступна`: it runs once the PR is opened, and the merge stays blocked until it passes.

The user opens and merges the PR in the browser under [main protection](../main-protection.md). Wait for the user to report the merge, then follow [implementation.md](../implementation.md) for verification and cleanup. Never merge locally or push `main`.

## CI result without `gh`

The repository is public, so Windows PowerShell 5.1 reads check runs anonymously, without `gh` or a token. Run this after the user opens the PR and after the user reports the merge, with the PR head commit or the merge commit on `main` as `<sha>`.

```powershell
(Invoke-RestMethod "https://api.github.com/repos/Bogdao27/my-agent-kit/commits/<sha>/check-runs" -Headers @{ 'User-Agent' = 'agent-kit' }).check_runs | Select-Object name, status, conclusion
```

Read the run named `Test-Kit`. It is done when `status` is `completed`. Report it with a [check status](../implementation.md#checks): `success` is `Пройдена`, `cancelled` is `Отменена`, any other `conclusion` is `Ошибка`. An empty list means the check has not started yet. If the request fails, ask the user to read the Checks tab of the PR or of the commit on `main` and report the result.

## Offline .NET toolchain

This machine cannot reach nuget.org. Online restore hangs on timeouts. Run the following in PowerShell from the solution directory.

```powershell
dotnet restore --source "$env:USERPROFILE\.nuget\packages"
```

Use `--no-restore` for subsequent build, test and publish commands. Use only the SDK and cached packages, including xUnit 2.9.3, Microsoft.NET.Test.Sdk 17.14.1, xunit.runner.visualstudio 3.1.4 and coverlet.collector 6.0.4.

Publish framework-dependent without a runtime identifier. The runtime packs needed for `-r`, self-contained or single-file publishing are unavailable offline.
