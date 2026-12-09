# Handoff: naftifine calculator design (2026-12-09)

Start the next discussion from this file. It holds the outcome of two sessions: a `/grill-with-docs` session on the design (session 1), and a session that chose the stack and the way the program is launched (session 2, «Stack and launch» below). Vocabulary is in [GLOSSARY.md](./GLOSSARY.md), decision rationale is in [docs/adr/](./docs/adr/), and the case's working rules are in [AGENTS.md](./AGENTS.md).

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
- Last entered Composition and Series mass are restored on the next launch.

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
- Calculation history.
- Copying the result into the journal's «Новая серия» panel.
- Overage, for now.

## Journal fixes the user will make (not the program)

- Series 301226: `Составы` lists HCl 5 % as 14.02 g, but 22.92 g was actually used.
- Naftifine lot is written `40825-С` in the journal. The certificate says `40826-С`. This is a journal typo; leave the journal alone.

## Stack and launch (session 2, 2026-12-09)

The stack, project layout, offline toolchain and deploy rules are in the case's [AGENTS.md](./AGENTS.md), with rationale in ADR-0003 and ADR-0004. Design points decided in this session that are not covered there:

- Catalog format: `catalog.json` via `System.Text.Json`, with Cyrillic written unescaped so the file stays editable in Notepad. The last Composition and Series mass go in a separate `state.json`.
- Shortcut on the desktop only, with no Start menu entry.
- Single instance: a second launch brings the open window to the front.
- Toolchain versions: SDK 10.0.404, runtime 10.0.15, `dotnet` on the user PATH. No Visual Studio.

## Next steps

1. Write the spec / issues in `.scratch/naftifine-calculator/` (see `docs/agents/issue-tracker.md`).
2. Implement test-first, starting with the calculation core.
