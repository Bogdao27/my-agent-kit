# Framework-dependent deploy that finds .NET by a relative path

.NET is not installed in the standard location. It is a per-user copy in `C:\tools\dotnet`, found through the user-level `DOTNET_ROOT` variable. The program is therefore published framework-dependent, as `NaftifineCalculator.exe` plus a few .dll files, into `C:\Users\b.efremov\НафтифинКалькулятор\`. The app host first looks for .NET at `..\..\..\tools\dotnet` relative to the exe (`AppHostDotNetSearch` = `AppRelative;EnvironmentVariable`, `AppHostRelativeDotNet`), and only then at `DOTNET_ROOT`. Both lookups were tested on the PC.

## Considered Options

- **Self-contained or single-file publish**: one exe that does not depend on the installed .NET, which would be neater and portable. Not possible offline: both need runtime packs (`Microsoft.NETCore.App.Runtime.win-x64`, `Microsoft.WindowsDesktop.App.Runtime.win-x64`, and `Microsoft.NET.ILLink.Tasks` for single-file) from nuget.org, and they are not in the local cache.
- **Rely on `DOTNET_ROOT` alone**, the SDK default for a non-standard location. Rejected: when the variable was removed in a test, the exe showed a "You must install .NET" dialog instead of starting. The variable could disappear with a profile reset or an IT policy change.

## Consequences

- Moving either the program folder or `C:\tools\dotnet` breaks the relative path. `DOTNET_ROOT` is then the fallback.
- A deploy script in the repo builds, runs the tests, publishes and creates the desktop shortcut «Калькулятор навесок». It never writes `catalog.json` or `state.json`. The program creates the catalog from its built-in initial list when the file is missing, so redeploying never resets user edits.
- A self-contained build for another PC (see ADR-0001) needs one session with internet access to fetch the runtime packs.
