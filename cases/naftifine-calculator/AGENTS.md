# Naftifine calculator

A Windows desktop program that turns a planned **Composition** and a **Series mass** into **Weighed amounts** for a Series of naftifine gel.

- Vocabulary: [GLOSSARY.md](./GLOSSARY.md). Use its terms in code, tests and issues.
- Decisions and rejected options: [docs/adr/](./docs/adr/).
- Agreed design, current state and next steps: [HANDOFF.md](./HANDOFF.md). Read it first when you resume the work.
- Spec and issues: `.scratch/naftifine-calculator/` at the repo root.

## Language

All UI text and the printed Weighing sheet are in Russian. The repo-wide language rules are in the root `AGENTS.md`.

## Stack

C# WPF on .NET 10, using only what ships with the SDK (ADR-0003). Source lives under `src/`:

- `NaftifineCalculator.Core`: calculation, catalog and model. It has no UI references, so tests cover every rule without WPF.
- `NaftifineCalculator.App`: WPF window, grid and Weighing sheet printing.
- `NaftifineCalculator.Tests`: xUnit, references Core only. Build Core test-first (`/tdd`).

## Offline toolchain

The lab PC cannot reach nuget.org, and an online restore hangs on timeouts.

- Restore from the local cache: `dotnet restore --source %USERPROFILE%\.nuget\packages`. The packages available are the ones already in that cache, among them xUnit 2.9.3, Microsoft.NET.Test.Sdk 17.14.1, xunit.runner.visualstudio 3.1.4 and coverlet.collector 6.0.4. Solve anything else with the SDK alone.
- Publish framework-dependent, with no runtime identifier. Setting `-r`, self-contained or single-file publishing all require runtime packs that are missing offline (ADR-0004).
- The App project keeps `AppHostDotNetSearch` = `AppRelative;EnvironmentVariable` and `AppHostRelativeDotNet` = `..\..\..\tools\dotnet`. They let the exe find the per-user .NET in `C:\tools\dotnet` when `DOTNET_ROOT` is missing (ADR-0004).

## Deploy and user data

- Target: `C:\Users\b.efremov\НафтифинКалькулятор\`, desktop shortcut «Калькулятор навесок». The deploy script `deploy.ps1` builds, tests and publishes there (usage in HANDOFF.md). Keep it UTF-8 with BOM so Windows PowerShell 5.1 reads its Cyrillic correctly.
- `catalog.json` in that folder is user data and the program's only data file. Deploy leaves it as it is, and the program seeds it from built-in defaults when the file is missing. The Composition is not saved between launches.
- A running calculator locks its files. Ask the user to close it before redeploying.
- The journal `Гель-нафтифин_журнал.xlsx` on `Y:` is read-only source material. The program has no access to it (ADR-0001).
