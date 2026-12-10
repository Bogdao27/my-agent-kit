namespace NaftifineCalculator.Core;

/// <summary>
/// The Component catalog: the known Components and the operations on them.
/// Every change goes straight to the <see cref="ICatalogStore"/>.
/// </summary>
public sealed class ComponentCatalog(ICatalogStore store)
{
    private readonly List<CatalogComponent> _components = [.. store.Load()];

    public IReadOnlyList<CatalogComponent> Components => _components;

    /// <summary>Finds a Component by name, ignoring case and surrounding spaces.</summary>
    public CatalogComponent? Find(string name)
    {
        var key = Normalize(name);
        return _components.FirstOrDefault(c => SameName(c.Name, key));
    }

    internal static string Normalize(string name) => name.Trim();

    internal static bool SameName(string a, string b) =>
        string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);
}
