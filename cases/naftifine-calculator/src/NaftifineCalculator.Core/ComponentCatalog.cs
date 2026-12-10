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

    internal static string Normalize(string name) => name.Trim();

    internal static bool SameName(string a, string b) =>
        string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);
}
