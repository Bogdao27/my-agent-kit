# Standalone offline desktop app, separate from the journal

The lab already keeps everything about a **Series** in the Excel journal `Гель-нафтифин_журнал.xlsx`, so the obvious home for the calculator would be a new sheet in it. Instead the calculator is a standalone Windows desktop program (.NET, already installed on the lab PC) that runs without internet access. The user asked for a program, not a spreadsheet. The program never reads or writes the journal: it keeps its own **Component catalog** in a file next to the executable and does not keep past **Compositions**, not even the last one. The journal remains the record of what was actually made.

## Considered Options

- **New sheet in the journal**: would reuse the journal's component list and past compositions. Rejected: the user wanted a program, and coupling the calculator to the journal's table layout would break the calculator whenever the journal is reorganised.
- **Single offline HTML file in a browser**: easier to copy to other PCs, but the catalog would live in browser storage and could be lost when the browser's site data is cleared.

## Consequences

- The calculator does not suggest the next **Series** number and does not check it against the journal. The user types the number on the **Weighing sheet** by hand.
- The program and its catalog file live in a local folder (`C:\Users\b.efremov\НафтифинКалькулятор\`), not on the `Y:` network drive, so it keeps working when the drive is unavailable.
- Running it on another PC would need a self-contained build, because that PC may not have the .NET runtime.
