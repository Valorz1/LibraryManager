using LibraryManager.Models;
using LibraryManager.Services;

namespace LibraryManager.UI;

public class ConsoleMenu(LibraryService library)
{
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("""

                === Library Manager ===
                1. List books
                2. Search books
                3. Add book
                4. Add member
                5. List members
                6. Lend book
                7. Return book
                8. Overdue loans
                0. Exit
                """);

            try
            {
                switch (Prompt("Choose"))
                {
                    case "1": PrintBooks(library.Books); break;
                    case "2": PrintBooks(library.Search(Prompt("Title or author"))); break;
                    case "3": AddBook(); break;
                    case "4": AddMember(); break;
                    case "5": PrintMembers(); break;
                    case "6": Lend(); break;
                    case "7": Return(); break;
                    case "8": PrintOverdue(); break;
                    case "0": return;
                    default: Console.WriteLine("Unknown option."); break;
                }
            }
            catch (LibraryException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (EndOfStreamException)
            {
                return; // Input closed (Ctrl+D / Ctrl+Z).
            }
        }
    }

    private void AddBook()
    {
        var book = library.AddBook(Prompt("Title"), Prompt("Author"), Prompt("ISBN"));
        Console.WriteLine($"Added book #{book.Id}.");
    }

    private void AddMember()
    {
        var member = library.AddMember(Prompt("Name"));
        Console.WriteLine($"Added member #{member.Id}.");
    }

    private void Lend()
    {
        var loan = library.Lend(PromptId("Book ID"), PromptId("Member ID"));
        Console.WriteLine($"Lent. Due back {loan.DueOn:dd MMM yyyy}.");
    }

    private void Return()
    {
        library.Return(PromptId("Book ID"));
        Console.WriteLine("Returned.");
    }

    private void PrintBooks(IEnumerable<Book> books)
    {
        var list = books.ToList();
        if (list.Count == 0) Console.WriteLine("No books found.");

        foreach (var b in list)
        {
            var status = library.IsAvailable(b.Id) ? "available" : "on loan";
            Console.WriteLine($"#{b.Id}  {b.Title} - {b.Author} (ISBN {b.Isbn}) [{status}]");
        }
    }

    private void PrintMembers()
    {
        if (library.Members.Count == 0) Console.WriteLine("No members yet.");
        foreach (var m in library.Members)
            Console.WriteLine($"#{m.Id}  {m.Name}");
    }

    private void PrintOverdue()
    {
        var overdue = library.OverdueLoans().ToList();
        if (overdue.Count == 0) Console.WriteLine("Nothing is overdue.");

        foreach (var (loan, book, member) in overdue)
            Console.WriteLine($"{book.Title} - {member.Name}, due {loan.DueOn:dd MMM yyyy}");
    }

    private static string Prompt(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private static int PromptId(string label) =>
        int.TryParse(Prompt(label), out var id)
            ? id
            : throw new LibraryException("Please enter a number.");
}
