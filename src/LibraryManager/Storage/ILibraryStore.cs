using LibraryManager.Models;

namespace LibraryManager.Storage;

public interface ILibraryStore
{
    LibraryData Load();
    void Save(LibraryData data);
}
