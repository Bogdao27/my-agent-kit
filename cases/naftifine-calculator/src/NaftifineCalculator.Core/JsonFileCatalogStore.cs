using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NaftifineCalculator.Core;

/// <summary>
/// Keeps the Component catalog in <c>catalog.json</c>, written with <c>System.Text.Json</c>
/// and Cyrillic left unescaped so the file stays editable in Notepad.
/// A missing file is created from <see cref="InitialCatalog"/>; a file that cannot be read
/// is reported with <see cref="CatalogFileException"/> and never overwritten.
/// Comments are refused: the next save would drop them, so such a file is reported as unreadable instead.
/// </summary>
public sealed class JsonFileCatalogStore(string path) : ICatalogStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        // The user may edit the file by hand; a stray trailing comma is harmless.
        AllowTrailingCommas = true,
    };

    public string Path { get; } = path;

    public IReadOnlyList<CatalogComponent> Load()
    {
        if (!File.Exists(Path))
        {
            Write(InitialCatalog.Components, e => new(
                $"Не удалось создать справочник компонентов в файле {Path}: {e.Message}\n\n" +
                "Проверьте, что в папку программы можно записывать, и запустите программу снова.", e));
            return InitialCatalog.Components;
        }

        string text;
        try
        {
            text = File.ReadAllText(Path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw Unreadable($"файл не открывается: {e.Message}", e);
        }

        if (FirstCommentLine(text) is { } commentLine)
        {
            throw Unreadable($"в файле есть комментарий (строка {commentLine}). Программа не хранит комментарии " +
                             "и стёрла бы их при следующем сохранении — удалите их.");
        }

        CatalogFile? file;
        try
        {
            file = JsonSerializer.Deserialize<CatalogFile>(text, Options);
        }
        catch (JsonException e)
        {
            var where = e.LineNumber is { } line
                ? $"строка {line + 1}, позиция {(e.BytePositionInLine ?? 0) + 1}"
                : "строка 1";
            throw Unreadable($"ошибка в записи JSON ({where}).", e);
        }

        if (file?.Components is not { } components)
        {
            throw Unreadable("в файле нет списка компонентов («components»).");
        }

        Validate(components);
        return components;
    }

    public void Save(IReadOnlyList<CatalogComponent> components) =>
        Write(components, e => new($"Не удалось сохранить справочник компонентов в файл {Path}: {e.Message}", e));

    /// <summary>Writes the catalog; a failed write is reported with the exception <paramref name="failure"/> makes.</summary>
    private void Write(IReadOnlyList<CatalogComponent> components, Func<Exception, CatalogFileException> failure)
    {
        // Write a temporary file first, so a failed write never leaves a half-written catalog.
        var temporary = Path + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(new CatalogFile(components), Options));
            File.Move(temporary, Path, overwrite: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            try
            {
                File.Delete(temporary);
            }
            catch (Exception cleanup) when (cleanup is IOException or UnauthorizedAccessException)
            {
                // The temporary file is harmless; the save error below is what matters.
            }

            throw failure(e);
        }
    }

    private void Validate(IReadOnlyList<CatalogComponent?> components)
    {
        var seen = new List<string>();
        for (var i = 0; i < components.Count; i++)
        {
            var component = components[i];
            if (component is null || string.IsNullOrWhiteSpace(component.Name))
            {
                throw Unreadable($"компонент № {i + 1} без названия.");
            }

            var name = component.Name;
            if (seen.Any(other => ComponentCatalog.SameName(other, name)))
            {
                throw Unreadable($"компонент «{name}» записан дважды.");
            }

            seen.Add(name);

            if (component.AcidRatio is <= 0)
            {
                throw Unreadable($"«{name}»: соотношение кислоты должно быть больше нуля.");
            }

            if (component.Solution is { } solution)
            {
                if (string.IsNullOrWhiteSpace(solution.StartingSubstanceName))
                {
                    throw Unreadable($"«{name}»: не указано исходное вещество раствора.");
                }

                if (solution.Concentration <= 0
                    || solution.StartingSubstanceConcentration < solution.Concentration
                    || solution.StartingSubstanceConcentration > 100)
                {
                    throw Unreadable($"«{name}»: концентрации раствора и исходного вещества должны быть больше нуля, " +
                                     "концентрация исходного вещества — не меньше концентрации раствора и не больше 100 %.");
                }
            }
        }
    }

    /// <summary>The line (from 1) of the first comment in the JSON text; null when there is none.</summary>
    private static int? FirstCommentLine(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        var reader = new Utf8JsonReader(bytes, new JsonReaderOptions
        {
            CommentHandling = JsonCommentHandling.Allow,
            AllowTrailingCommas = true,
        });
        try
        {
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.Comment)
                {
                    return bytes.AsSpan(0, (int)reader.TokenStartIndex).Count((byte)'\n') + 1;
                }
            }
        }
        catch (JsonException)
        {
            // Malformed JSON is reported by the deserializer, with its position.
        }

        return null;
    }

    private CatalogFileException Unreadable(string reason, Exception? inner = null) =>
        new($"Не удалось прочитать справочник компонентов из файла {Path}: {reason}\n\n" +
            "Файл не изменён. Исправьте его в Блокноте и запустите программу снова.", inner);

    private sealed record CatalogFile(IReadOnlyList<CatalogComponent>? Components);
}
