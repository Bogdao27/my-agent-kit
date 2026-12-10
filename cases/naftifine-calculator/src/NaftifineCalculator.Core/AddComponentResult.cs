namespace NaftifineCalculator.Core;

public enum AddComponentResult
{
    /// <summary>A catalog Component was added to the Composition.</summary>
    Added,

    /// <summary>The name was not in the Component catalog: it was saved there as a plain Component and added to the Composition.</summary>
    AddedToCatalog,

    /// <summary>The Component is already in the Composition; nothing was added.</summary>
    AlreadyInComposition,
}
