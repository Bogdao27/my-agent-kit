namespace NaftifineCalculator.Core;

/// <summary>Built-in Component catalog the program starts from when it has no catalog of its own.</summary>
public static class InitialCatalog
{
    public const string PurifiedWater = "Вода очищенная";
    public const string HydrochloricAcid5 = "HCl, 5-% раствор";
    public const string Chitosan = "Хитозан";

    public static IReadOnlyList<CatalogComponent> Components { get; } =
    [
        new(PurifiedWater),
        new(HydrochloricAcid5, new SolutionProperties(5m, "HCl 36 %", 36m)),
        new("NaOH, 10-% раствор", new SolutionProperties(10m, "NaOH 100 %", 100m)),
        new("Нафтифина гидрохлорид"),
        new("ДМСО"),
        new("Мочевина"),
        new("Макрогол 4000"),
        new("ПЭГ 400"),
        new("ГПМЦ К200М"),
        new("ГПМЦ 4000"),
        new(Chitosan, AcidRatio: 5.73m),
        new("Хитозана гидрохлорид"),
        new("Глицерин"),
        new("Пропиленгликоль"),
        new("Лимонная кислота"),
        new("Уксусная кислота (ледяная)"),
    ];
}
