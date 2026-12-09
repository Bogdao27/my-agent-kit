# Component catalog names substances, not lots

The journal names every **Component** together with its supplier lot and often its manufacturer, e.g. `ДМСО (с. 251122/2251222)`. The **Component catalog** deliberately drops both and keeps only substance and grade (`ДМСО`, `ГПМЦ 4000`, `Хитозан`), because lots change with every delivery and the catalog would otherwise keep growing stale entries. As a consequence the **Acid ratio** belongs to `Хитозан` itself, not to a chitosan lot. When a new lot needs a different amount of acid, the user edits the single ratio in the catalog (currently 5.73 g/g, from **Series** 301226).

## Considered Options

- **One catalog entry per lot, with the Acid ratio stored per lot**: this was the first agreed design, since acid consumption varies between chitosan lots (see **Series** 251026, 261026, 301226). It was dropped once lot numbers were removed from component names. The old chitosan `CSPSN-190909` was not carried into the catalog.
