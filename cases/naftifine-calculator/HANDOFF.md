# Handoff: naftifine calculator design (2026-12-09)

Start the next discussion from this file. It holds the outcome of three sessions: a `/grill-with-docs` session on the design (session 1), a session that chose the stack and the way the program is launched (session 2, «Stack and launch» below), and a session that fixed the user's acceptance scenario (session 3, «Acceptance scenario» below). Vocabulary is in [GLOSSARY.md](./GLOSSARY.md), decision rationale is in [docs/adr/](./docs/adr/), and the case's working rules are in [AGENTS.md](./AGENTS.md).

## Goal

A calculator that turns a planned **Composition** (chosen by the user) and a **Series mass** into **Weighed amounts** for the next **Series** of naftifine gel.

## Source material (read-only)

- Journal: `Y:\Департамент развития\ОПР\WORK\Нафтифин гель\Гель-нафтифин_журнал.xlsx`. Sheets: Главная, Новая серия, Перенос, Серии (`tblSeries`), Карточка, Этапы (`tblStages`), Составы (`tblComp`: Серия · Компонент (партия) · Масса, г · Примечание · Доля, %), Замеры pH (`tblPH`), Планы (`tblPlans`), Списки (component list in column L).
- Past series masses: 100, 130, 200, 300 and 500 g. Water is almost always the remainder.
- Quality certificates: `…\Нафтифин гель\Субстанция\Сертификаты качества\`.
- No Python or Node on the PC. .NET 10 SDK and the WindowsDesktop runtime are installed at `C:\tools\dotnet`.

## Agreed design

**Form** (see ADR-0001)
- Standalone Windows desktop program (.exe on .NET), offline, for this PC only. The UI is in Russian.
- It lives in `C:\Users\b.efremov\НафтифинКалькулятор\` together with its catalog file. Source code goes in `cases/naftifine-calculator/`.
- It never reads or writes the journal.

**Calculation**
- Inputs: the **Series mass** in grams, plus the Components with their **Shares** in % (w/w). Components are picked from the **Component catalog**, and new ones can be added during a calculation.
- **Series mass** = sum of all **Weighed amounts**, with no overage. An overage field may be added later.
- Exactly one **Balance component** («до 100 %»). It defaults to «Вода очищенная» when that is present and can be moved to another component. It absorbs the rounding remainder, so the sum of Weighed amounts equals the Series mass exactly.
- Without a Balance component, the program warns when Shares do not add up to 100 %.
- Weighed amounts are rounded to 0.01 g, half away from zero («школьное»: 12.345 → 12.35), not .NET's default banker's rounding. Arithmetic uses `decimal`.
- The user sets the component order (move up/down). It is the order of addition.
- **Acid ratio**: applies only when the Composition contains both `Хитозан` and `HCl, 5-% раствор`. Then acid = chitosan Weighed amount × ratio, and the acid's Share field is locked and labelled «по хитозану».
  - The ratio is 5.73 g/g: 22.92 g of solution for 4 g of chitosan in Series 301226.
  - If no ratio is set, the program asks for one and saves it to the catalog. An «задать долю вручную» escape sets the Share manually for that one calculation.
  - If acid is absent, nothing is added and no warning is shown. `Хитозана гидрохлорид` is excluded from the rule.
- **Solution component**: shown as the total Weighed amount plus a breakdown into **Starting substance** + water. Example: 22.92 g of HCl 5 % = 3.18 g of HCl 36 % + 19.74 g of water.
- Weighed amounts are recalculated on every change to the Series mass, a Share or the Component order. There is no «Рассчитать» button.
- Every launch starts with an empty Composition and Series mass; nothing from the previous calculation is kept. Only the Component catalog persists: new Components and Acid ratios are saved to it. (Session 1 had agreed to restore the last Composition; session 3 dropped this.)

**Output**
- On-screen table and printing. No copy-to-clipboard.
- **Weighing sheet**:
  - header: Series number (typed by hand), date, Series mass;
  - table: № · Компонент · Доля, % · Навеска, г;
  - breakdown lines under each solution, then «Итого»;
  - no «Факт» column and no signature line.

**Initial catalog** (see ADR-0002: no lots or manufacturers in names)

| Component | Properties |
|---|---|
| Вода очищенная | default Balance component |
| HCl, 5-% раствор | solution 5 %, from HCl 36 % |
| NaOH, 10-% раствор | solution 10 %, from NaOH 100 % |
| Нафтифина гидрохлорид | |
| ДМСО | |
| Мочевина | |
| Макрогол 4000 | |
| ПЭГ 400 | |
| ГПМЦ К200М | |
| ГПМЦ 4000 | |
| Хитозан | Acid ratio 5.73 g/g |
| Хитозана гидрохлорид | |
| Глицерин | |
| Пропиленгликоль | |
| Лимонная кислота | |
| Уксусная кислота (ледяная) | |

## Explicitly out of scope

- Templates from past Series.
- Potency correction (assay or loss on drying).
- pH-adjusting («до pH») components, no longer practised.
- Calculation history, including restoring the last Composition on the next launch.
- Copying the result into the journal's «Новая серия» panel.
- Overage, for now.

## Journal fixes the user will make (not the program)

- Series 301226: `Составы` lists HCl 5 % as 14.02 g, but 22.92 g was actually used.
- Naftifine lot is written `40825-С` in the journal. The certificate says `40826-С`. This is a journal typo; leave the journal alone.

## Stack and launch (session 2, 2026-12-09)

The stack, project layout, offline toolchain and deploy rules are in the case's [AGENTS.md](./AGENTS.md), with rationale in ADR-0003 and ADR-0004. Design points decided in this session that are not covered there:

- Catalog format: `catalog.json` via `System.Text.Json`, with Cyrillic written unescaped so the file stays editable in Notepad. Comments in it are refused as unreadable, because the next save would silently drop them; trailing commas are accepted. It is the program's only data file; there is no `state.json` (dropped in session 3).
- Shortcut on the desktop only, with no Start menu entry.
- Single instance: a second launch brings the open window to the front.
- Toolchain versions: SDK 10.0.404, runtime 10.0.15, `dotnet` on the user PATH. No Visual Studio.

## Acceptance scenario (session 3, 2026-12-10)

The user accepts the calculator when this works end to end. The spec must cover it.

1. The user opens the calculator from the desktop shortcut. The header shows today's date and an empty Series number field; the user types the number (the program does not read the journal, so it cannot suggest one).
2. The user enters the Series mass in grams. The Composition is empty.
3. A button adds Components from the Component catalog; a Component not in the catalog can be entered and is saved to it. Up/down moves set the order of addition.
4. The user enters the Share of each Component, except the Balance component (computed «до 100 %») and `HCl, 5-% раствор` when `Хитозан` is present (computed «по хитозану»).
5. Weighed amounts appear at once, with the breakdown under each Solution component and «Итого» equal to the Series mass.
6. The user prints the Weighing sheet.

## Next steps

1. Done in session 3: the spec is `.scratch/naftifine-calculator/spec.md` (in Russian). It covers the whole program as one version, with the calculation model in Core as the single test seam.
2. Done: the spec is split into four issues in `.scratch/naftifine-calculator/issues/`, a linear chain 01 → 02 → 03 → 04 (composition calculation; catalog file, solutions and acid; Weighing sheet printing; deploy and acceptance).
3. Done: issues 01–04 are implemented on the integration branch `spec-naftifine-calculator`. Issue 04 added the deploy script and single instance (a named mutex and event in `SingleInstance.cs`, checked in `App.OnStartup`).
4. Done: the user ran the real deploy into `C:\Users\b.efremov\НафтифинКалькулятор\`, launched the program from the desktop shortcut and accepted it after walking all six steps of the acceptance scenario on the installed program.

## Deploy

Close the calculator, then from the root of a checkout that has the calculator's code (on `main` once the spec branch is merged) run the command below. The script finds the solution relative to itself, so it can also be run from any folder by its full path.

```
powershell -ExecutionPolicy Bypass -File cases\naftifine-calculator\deploy.ps1
```

The script restores offline, builds Release, runs the tests and stops if any fail. It publishes framework-dependent with no RID into a staging folder under `bin\`, waits while the calculator runs from the target folder or any file to be replaced is locked (Enter rechecks, `q` cancels), copies the files into `C:\Users\b.efremov\НафтифинКалькулятор\` and writes the desktop shortcut «Калькулятор навесок». It never writes or deletes `catalog.json`, and it does not remove files left by older versions. `-TargetDir` and `-ShortcutDir` redirect a trial run to a scratch folder. The script must stay UTF-8 with BOM: Windows PowerShell 5.1 reads a BOM-less script as ANSI and garbles the Cyrillic paths.
