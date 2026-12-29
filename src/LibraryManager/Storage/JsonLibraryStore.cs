using System.Text.Json;
using LibraryManager.Models;

namespace LibraryManager.Storage;

public class JsonLibraryStore(string path) : ILibraryStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public LibraryData Load()
    {
        if (!File.Exists(path))
            return new LibraryData();

        try
        {
            return JsonSerializer.Deserialize<LibraryData>(File.ReadAllText(path), Options)
                   ?? throw new InvalidDataException($"'{path}' contains no library data.");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"'{path}' is not a valid library file.", ex);
        }
    }

    public void Save(LibraryData data)
    {
        // Write to a temporary file first so a crash cannot leave a half-written library.
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(data, Options));
        File.Move(temp, path, overwrite: true);
    }
}
