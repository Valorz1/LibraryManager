using LibraryManager.Models;
using LibraryManager.Storage;

namespace LibraryManager.Services;

public class LibraryService
{
    public const int LoanDays = 14;
    public const int MaxLoansPerMember = 3;

    private readonly ILibraryStore _store;
    private readonly TimeProvider _clock;
    private readonly LibraryData _data;

    public LibraryService(ILibraryStore store, TimeProvider? clock = null)
    {
        _store = store;
        _clock = clock ?? TimeProvider.System;
        _data = store.Load();
    }

    private DateOnly Today => DateOnly.FromDateTime(_clock.GetLocalNow().DateTime);

    public IReadOnlyList<Book> Books => _data.Books;
    public IReadOnlyList<Member> Members => _data.Members;

    public Book AddBook(string title, string author, string isbn)
    {
        title = Require(title, "Title");
        author = Require(author, "Author");
        isbn = Require(isbn, "ISBN");

        if (_data.Books.Any(b => b.Isbn.Equals(isbn, StringComparison.OrdinalIgnoreCase)))
            throw new LibraryException($"A book with ISBN {isbn} already exists.");

        var book = new Book
        {
            Id = _data.Books.Select(b => b.Id).DefaultIfEmpty().Max() + 1,
            Title = title,
            Author = author,
            Isbn = isbn
        };
        _data.Books.Add(book);
        _store.Save(_data);
        return book;
    }

    public Member AddMember(string name)
    {
        var member = new Member
        {
            Id = _data.Members.Select(m => m.Id).DefaultIfEmpty().Max() + 1,
            Name = Require(name, "Name")
        };
        _data.Members.Add(member);
        _store.Save(_data);
        return member;
    }

    public IEnumerable<Book> Search(string term) =>
        _data.Books
            .Where(b => b.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                     || b.Author.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(b => b.Title);

    public bool IsAvailable(int bookId) =>
        !_data.Loans.Any(l => l.BookId == bookId && l.IsActive);

    public Loan Lend(int bookId, int memberId)
    {
        var book = FindBook(bookId);
        var member = _data.Members.FirstOrDefault(m => m.Id == memberId)
                     ?? throw new LibraryException($"No member with ID {memberId}.");

        if (!IsAvailable(bookId))
            throw new LibraryException($"'{book.Title}' is already on loan.");

        if (_data.Loans.Count(l => l.MemberId == memberId && l.IsActive) >= MaxLoansPerMember)
            throw new LibraryException($"{member.Name} already has {MaxLoansPerMember} books.");

        var loan = new Loan
        {
            BookId = bookId,
            MemberId = memberId,
            LoanedOn = Today,
            DueOn = Today.AddDays(LoanDays)
        };
        _data.Loans.Add(loan);
        _store.Save(_data);
        return loan;
    }

    public Loan Return(int bookId)
    {
        var book = FindBook(bookId);
        var loan = _data.Loans.FirstOrDefault(l => l.BookId == bookId && l.IsActive)
                   ?? throw new LibraryException($"'{book.Title}' is not on loan.");

        loan.ReturnedOn = Today;
        _store.Save(_data);
        return loan;
    }

    public IEnumerable<(Loan Loan, Book Book, Member Member)> OverdueLoans() =>
        from loan in _data.Loans
        where loan.IsOverdue(Today)
        join book in _data.Books on loan.BookId equals book.Id
        join member in _data.Members on loan.MemberId equals member.Id
        orderby loan.DueOn
        select (loan, book, member);

    private Book FindBook(int id) =>
        _data.Books.FirstOrDefault(b => b.Id == id)
        ?? throw new LibraryException($"No book with ID {id}.");

    private static string Require(string value, string field) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new LibraryException($"{field} cannot be empty.")
            : value.Trim();
}
