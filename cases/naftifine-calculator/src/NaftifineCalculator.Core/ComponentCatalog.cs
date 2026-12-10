namespace NaftifineCalculator.Core;

/// <summary>
/// The Component catalog: the known Components and the operations on them.
/// Every change goes straight to the <see cref="ICatalogStore"/>; when saving fails, the catalog stays as it was.
/// </summary>
public sealed class ComponentCatalog(ICatalogStore store)
{
    private List<CatalogComponent> _components = [.. store.Load()];

    public IReadOnlyList<CatalogComponent> Components => _components;

    /// <summary>Finds a Component by name, ignoring case and surrounding spaces.</summary>
    public CatalogComponent? Find(string name)
    {
        var key = Normalize(name);
        return _components.FirstOrDefault(c => SameName(c.Name, key));
    }

    /// <summary>Adds a plain Component (no Solution properties, no Acid ratio) at the end and saves the catalog.</summary>
    public CatalogComponent Add(string name)
    {
        var component = new CatalogComponent(Normalize(name));
        SaveAs([.. _components, component]);
        return component;
    }

    /// <summary>Puts the Component in place of the one with the same name, or at the end, and saves the catalog.</summary>
    public void Put(CatalogComponent component)
    {
        List<CatalogComponent> changed = [.. _components];
        var index = changed.FindIndex(c => SameName(c.Name, component.Name));
        if (index < 0)
        {
            changed.Add(component);
        }
        else
        {
            changed[index] = component;
        }

        SaveAs(changed);
    }

    private void SaveAs(List<CatalogComponent> components)
    {
        store.Save(components);
        _components = components;
    }

    /// <summary>
    /// The one rule for telling Component names apart: case and surrounding spaces do not count.
    /// The window uses it too, so it matches rows to Components the way the model does.
    /// </summary>
    public static IEqualityComparer<string> NameComparer { get; } = new ComponentNameComparer();

    internal static string Normalize(string name) => name.Trim();

    internal static bool SameName(string a, string b) => NameComparer.Equals(a, b);

    private sealed class ComponentNameComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y) =>
            x is null || y is null
                ? x is null && y is null
                : StringComparer.OrdinalIgnoreCase.Equals(Normalize(x), Normalize(y));

        public int GetHashCode(string name) => StringComparer.OrdinalIgnoreCase.GetHashCode(Normalize(name));
    }
}
