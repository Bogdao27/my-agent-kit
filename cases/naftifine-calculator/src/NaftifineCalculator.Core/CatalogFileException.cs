namespace NaftifineCalculator.Core;

/// <summary>
/// The catalog file cannot be read or written. The message is for the user, in Russian,
/// and names the file and the reason; when the catalog could not be loaded at startup, it also says what to do.
/// </summary>
public sealed class CatalogFileException(string message, Exception? innerException = null)
    : Exception(message, innerException);
