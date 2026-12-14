# TECH-OPR

Use the [local Markdown tracker](../issue-tracker-local.md) for specs and tickets. Git pushes work here. The GitHub CLI is unavailable.

## Pull requests

Skip draft PR creation, including under `/implement-spec`. After review and the local status commit for tracked work, push the branch. Give the user a compare link (`https://github.com/Bogdao27/my-agent-kit/compare/main...<branch>?expand=1`), a Russian title and the complete PR body.

The user opens and merges the PR in the browser. Under [main protection](../main-protection.md) the browser offers only Merge commit, and merging requires a passing `Test-Kit` check. Wait for the user to report the merge, then follow [implementation.md](../implementation.md) for verification and cleanup. Never merge locally or push `main`.

## Offline .NET toolchain

This machine cannot reach nuget.org. Online restore hangs on timeouts. Run the following in PowerShell from the solution directory.

```powershell
dotnet restore --source "$env:USERPROFILE\.nuget\packages"
```

Use `--no-restore` for subsequent build, test and publish commands. Use only the SDK and cached packages, including xUnit 2.9.3, Microsoft.NET.Test.Sdk 17.14.1, xunit.runner.visualstudio 3.1.4 and coverlet.collector 6.0.4.

Publish framework-dependent without a runtime identifier. The runtime packs needed for `-r`, self-contained or single-file publishing are unavailable offline.
