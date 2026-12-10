using NaftifineCalculator.Core;

namespace NaftifineCalculator.Tests;

public sealed class JsonFileCatalogStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "naftifine-tests-" + Guid.NewGuid().ToString("N"));

    public JsonFileCatalogStoreTests() => Directory.CreateDirectory(_folder);

    private string CatalogPath => Path.Combine(_folder, "catalog.json");

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void A_missing_file_is_created_from_the_initial_catalog_of_16_components()
    {
        var store = new JsonFileCatalogStore(CatalogPath);

        var loaded = store.Load();

        Assert.Equal(InitialCatalog.Components, loaded);
        Assert.Equal(16, loaded.Count);
        Assert.True(File.Exists(CatalogPath));
        Assert.Equal(InitialCatalog.Components, new JsonFileCatalogStore(CatalogPath).Load());
    }

    [Fact]
    public void A_saved_catalog_is_read_back_unchanged()
    {
        CatalogComponent[] components =
        [
            new("Карбомер"),
            new("KOH, 20-% раствор", new SolutionProperties(20m, "KOH 85 %", 85m)),
            new("Хитозан", AcidRatio: 6.125m),
        ];

        new JsonFileCatalogStore(CatalogPath).Save(components);

        Assert.Equal(components, new JsonFileCatalogStore(CatalogPath).Load());
    }

    [Fact]
    public void Cyrillic_is_written_unescaped_so_the_file_reads_in_notepad()
    {
        new JsonFileCatalogStore(CatalogPath).Save([new("Хитозана гидрохлорид"), new("HCl, 5-% раствор", new SolutionProperties(5m, "HCl 36 %", 36m))]);

        var text = File.ReadAllText(CatalogPath);

        Assert.Contains("\"Хитозана гидрохлорид\"", text);
        Assert.Contains("\"HCl, 5-% раствор\"", text);
        Assert.DoesNotContain("\\u", text);
    }

    [Theory]
    [InlineData("{ \"components\": [ { \"name\": \"ДМСО\" ", "строка 1")]
    [InlineData("не JSON", "строка 1")]
    [InlineData("", "строка 1")]
    [InlineData("{ }", "нет списка компонентов")]
    [InlineData("{ \"components\": null }", "нет списка компонентов")]
    [InlineData("{ \"components\": [ { \"acidRatio\": 5 } ] }", "без названия")]
    [InlineData("{ \"components\": [ { \"name\": \"  \" } ] }", "без названия")]
    [InlineData("{ \"components\": [ { \"name\": \"ДМСО\" }, { \"name\": \"дмсо\" } ] }", "«дмсо» записан дважды")]
    [InlineData("{ \"components\": [ { \"name\": \"Хитозан\", \"acidRatio\": 0 } ] }", "«Хитозан»: соотношение кислоты")]
    [InlineData("{ \"components\": [ { \"name\": \"R\", \"solution\": { \"concentration\": 5, \"startingSubstanceName\": \"S\", \"startingSubstanceConcentration\": 0 } } ] }", "«R»: концентрации раствора")]
    [InlineData("{ \"components\": [ { \"name\": \"R\", \"solution\": { \"concentration\": 40, \"startingSubstanceName\": \"S\", \"startingSubstanceConcentration\": 36 } } ] }", "«R»: концентрации раствора")]
    [InlineData("{ \"components\": [ { \"name\": \"R\", \"solution\": { \"concentration\": 5, \"startingSubstanceConcentration\": 36 } } ] }", "«R»: не указано исходное вещество")]
    public void An_unreadable_file_gives_a_message_with_the_reason_and_is_left_untouched(string content, string reason)
    {
        File.WriteAllText(CatalogPath, content);

        var error = Assert.Throws<CatalogFileException>(() => new JsonFileCatalogStore(CatalogPath).Load());

        Assert.Contains(CatalogPath, error.Message);
        Assert.Contains(reason, error.Message);
        Assert.Equal(content, File.ReadAllText(CatalogPath));
    }
}
