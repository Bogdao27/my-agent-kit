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

## Verification

Verify every change before calling it done, with the step for each layer it touches. The user's installed copy in the target folder and the desktop shortcut stay out of reach: you verify on build output and scratch folders, and the user runs the real deploy.

1. **Tests** (any change). From this folder, restore offline (above), then `dotnet test --no-restore`. Done when every test passes and the build reports 0 warnings.
2. **Window** (any App change, and Core changes that alter what the window shows). Run `src\NaftifineCalculator.App\bin\Debug\net10.0-windows\NaftifineCalculator.exe`; it seeds its own `catalog.json` next to itself. Ask the user to close their installed calculator first: single instance uses fixed names (`SingleInstance.cs`), so a dev build started beside it only brings the installed window forward and exits. Drive the window through UI Automation from Windows PowerShell (`UIAutomationClient`); controls are found by their Russian names, and the Series mass box has the AutomationId `SeriesMassBox`. Done when the reference series gives the expected weighed amounts:
   - Series 301226, Series mass 100 g, `Хитозан` 4 %, `HCl, 5-% раствор`, `Вода очищенная`.
   - Хитозан 4,00 g; acid 22,92 g «по хитозану», broken down into 3,18 g HCl 36 % and 19,74 g water; water 73,08 g «до 100 %»; «Итого» 100,00.
3. **Weighing sheet** (printing changes). Print the series above and inspect the PDF. The default printer is the physical FS-1030MFP, so select «Microsoft Print to PDF» and confirm it is selected before pressing «Печать»; save the PDF to your scratch folder. Done when the PDF shows the header (Series number, date, Series mass), the table «№ · Компонент · Доля, % · Навеска, г» in order of addition, the breakdown lines, the «до 100 %» / «по хитозану» labels and «Итого», and the «Печать…» button is disabled while the sheet has an error.
4. **Deploy** (changes to `deploy.ps1`, single instance or publish settings). Run the script under Windows PowerShell 5.1 with `-TargetDir` and `-ShortcutDir` pointing into a scratch folder with Cyrillic in its path. Done when the shortcut starts the program, a second launch brings the first window forward with one process left, and a hand-edited `catalog.json` in the trial target survives a redeploy byte for byte.

Close every calculator process you started and delete the scratch output when you finish.
