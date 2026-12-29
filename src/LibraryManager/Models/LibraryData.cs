namespace LibraryManager.Models;

/// <summary>Everything that gets saved to disk.</summary>
public class LibraryData
{
    public List<Book> Books { get; init; } = [];
    public List<Member> Members { get; init; } = [];
    public List<Loan> Loans { get; init; } = [];
}
