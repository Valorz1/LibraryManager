using LibraryManager.Services;
using LibraryManager.Storage;
using LibraryManager.UI;

var path = args.Length > 0 ? args[0] : "library.json";

try
{
    var library = new LibraryService(new JsonLibraryStore(path));
    new ConsoleMenu(library).Run();
    return 0;
}
catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Could not use the library file: {ex.Message}");
    return 1;
}
