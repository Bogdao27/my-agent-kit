namespace NaftifineCalculator.Core;

/// <summary>
/// Where the Component catalog lives between launches. Ticket 01 keeps it in memory;
/// ticket 02 adds a <c>catalog.json</c> store behind the same interface.
/// </summary>
public interface ICatalogStore
{
    IReadOnlyList<CatalogComponent> Load();

    void Save(IReadOnlyList<CatalogComponent> components);
}

/// <summary>A catalog store that keeps the catalog in memory only. Used by tests and by ticket 01's window.</summary>
public sealed class InMemoryCatalogStore(IEnumerable<CatalogComponent> components) : ICatalogStore
{
    private IReadOnlyList<CatalogComponent> _components = [.. components];

    public IReadOnlyList<CatalogComponent> Load() => _components;

    public void Save(IReadOnlyList<CatalogComponent> components) => _components = [.. components];
}
