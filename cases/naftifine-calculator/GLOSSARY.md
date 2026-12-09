# Naftifine Calculator

Lab development of a naftifine gel. The calculator turns a planned **Composition** and a **Series mass** into **Weighed amounts** for the next **Series**. Russian lab terms are given in parentheses.

## Language

### Series and composition

**Series** (серия):
One experimental batch of gel, identified by a number in the format `NNMMYY` (sequence number, month, year), e.g. `190926`.
_Avoid_: Batch, experiment, sample

**Component** (компонент):
One ingredient of a **Series**, named by substance and grade only, without supplier lot or manufacturer, e.g. `ДМСО`, `ГПМЦ 4000`.
_Avoid_: Ingredient, substance, raw material, lot

**Composition** (состав):
The ordered set of **Components** of a **Series** together with their **Shares**. The order is the order of addition.
_Avoid_: Recipe, formula

**Share** (доля, %):
The mass fraction of a **Component** in the **Series**, in percent (w/w).
_Avoid_: Concentration, percentage, part

**Series mass** (масса серии):
The total mass of a **Series** in grams. It equals the sum of all **Weighed amounts**, with no overage for losses.
_Avoid_: Batch size, quantity, volume

**Weighed amount** (навеска):
The mass of a **Component** to weigh out for a **Series**, in grams, rounded to 0.01 g.
_Avoid_: Mass, amount, portion

**Weighing sheet** (лист навесок):
The printed list of **Weighed amounts** for one **Series**, headed by the **Series** number, date and **Series mass**.
_Avoid_: Report, printout, protocol

### Special components

**Balance component** (компонент «до 100 %»):
The single **Component** of a **Composition** whose **Share** is whatever remains to reach 100 %. Usually purified water.
_Avoid_: q.s., filler, remainder

**Solution component** (раствор):
A **Component** that is itself a solution, e.g. `HCl, 5-% раствор`. Its **Share** and **Weighed amount** refer to the whole solution. The amount is broken down into **Starting substance** and water.
_Avoid_: Reagent, stock

**Starting substance** (исходное вещество):
What a **Solution component** is prepared from, with its own concentration, e.g. concentrated HCl 36 % or solid NaOH 100 %.
_Avoid_: Stock, concentrate, solute

**Component catalog** (справочник компонентов):
The list of known **Components** with their properties (solution concentrations, **Acid ratio**s), from which a **Composition** is assembled.
_Avoid_: Library, dictionary, list

**Acid ratio** (соотношение кислоты):
Grams of `HCl, 5-% раствор` needed per 1 g of `Хитозан` to dissolve it. The acid's **Weighed amount** follows from the chitosan's **Weighed amount** and this ratio, not from a **Share**. For example, 5.73 g/g, established in **Series** 301226. It changes when a new chitosan lot behaves differently. It does not apply to `Хитозана гидрохлорид`.
_Avoid_: Acid share, molar ratio