namespace NaftifineCalculator.Core;

public enum AddComponentResult
{
    Added,

    /// <summary>The Component is already in the Composition; nothing was added.</summary>
    AlreadyInComposition,

    /// <summary>The name is not in the Component catalog; nothing was added. Ticket 02 replaces this outcome.</summary>
    NotInCatalog,
}
