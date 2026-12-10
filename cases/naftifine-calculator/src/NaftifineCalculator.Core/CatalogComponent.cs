namespace NaftifineCalculator.Core;

/// <summary>
/// One entry of the Component catalog: a substance named without lot or manufacturer (ADR-0002),
/// with optional properties.
/// </summary>
/// <param name="Name">Substance and grade, e.g. «ДМСО», «ГПМЦ 4000».</param>
/// <param name="Solution">Set when the Component is a Solution component.</param>
/// <param name="AcidRatio">Grams of «HCl, 5-% раствор» per 1 g of this Component; set only for «Хитозан».</param>
public sealed record CatalogComponent(string Name, SolutionProperties? Solution = null, decimal? AcidRatio = null);

/// <summary>
/// What a Solution component is made from: its own concentration and its Starting substance.
/// Concentrations are in % (w/w).
/// </summary>
public sealed record SolutionProperties(
    decimal Concentration,
    string StartingSubstanceName,
    decimal StartingSubstanceConcentration);
