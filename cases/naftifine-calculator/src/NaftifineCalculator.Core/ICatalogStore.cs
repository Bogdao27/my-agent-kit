namespace NaftifineCalculator.Core;

/// <summary>
/// Where the Component catalog lives between launches: <see cref="JsonFileCatalogStore"/> in the program,
/// an in-memory store in tests.
/// </summary>
public interface ICatalogStore
{
    IReadOnlyList<CatalogComponent> Load();

    void Save(IReadOnlyList<CatalogComponent> components);
}
