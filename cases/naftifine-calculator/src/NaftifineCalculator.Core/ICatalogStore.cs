namespace NaftifineCalculator.Core;

/// <summary>
/// Where the Component catalog lives between launches: <see cref="JsonFileCatalogStore"/> in the program,
/// <see cref="InMemoryCatalogStore"/> in tests.
/// </summary>
public interface ICatalogStore
{
    IReadOnlyList<CatalogComponent> Load();

    void Save(IReadOnlyList<CatalogComponent> components);
}

/// <summary>A catalog store that keeps the catalog in memory only. Used by tests.</summary>
public sealed class InMemoryCatalogStore(IEnumerable<CatalogComponent> components) : ICatalogStore
{
    private IReadOnlyList<CatalogComponent> _components = [.. components];

    public IReadOnlyList<CatalogComponent> Load() => _components;

    public void Save(IReadOnlyList<CatalogComponent> components) => _components = [.. components];
}
