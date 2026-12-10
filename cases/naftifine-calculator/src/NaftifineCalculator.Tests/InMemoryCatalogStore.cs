using NaftifineCalculator.Core;

namespace NaftifineCalculator.Tests;

/// <summary>A catalog store that keeps the catalog in memory only.</summary>
public sealed class InMemoryCatalogStore(IEnumerable<CatalogComponent> components) : ICatalogStore
{
    private IReadOnlyList<CatalogComponent> _components = [.. components];

    public IReadOnlyList<CatalogComponent> Load() => _components;

    public void Save(IReadOnlyList<CatalogComponent> components) => _components = [.. components];
}
