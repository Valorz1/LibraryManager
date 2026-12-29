using LibraryManager.Models;
using LibraryManager.Services;
using LibraryManager.Storage;
using Xunit;

namespace LibraryManager.Tests;

public class LibraryServiceTests
{
    private sealed class MemoryStore : ILibraryStore
    {
        private readonly LibraryData _data = new();
        public LibraryData Load() => _data;
        public void Save(LibraryData data) { }
    }

    private sealed class FakeClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private readonly FakeClock _clock = new();
    private readonly LibraryService _library;

    public LibraryServiceTests() => _library = new LibraryService(new MemoryStore(), _clock);

    private Book AddBook(string isbn = "1") => _library.AddBook("Dune", "Frank Herbert", isbn);

    [Fact]
    public void AddBook_RejectsDuplicateIsbn()
    {
        AddBook();
        Assert.Throws<LibraryException>(() => AddBook());
    }

    [Fact]
    public void AddMember_RejectsBlankName() =>
        Assert.Throws<LibraryException>(() => _library.AddMember("  "));

    [Fact]
    public void Search_IgnoresCase()
    {
        AddBook();
        Assert.Single(_library.Search("herbert"));
    }

    [Fact]
    public void Lend_MakesBookUnavailableUntilReturned()
    {
        var book = AddBook();
        var member = _library.AddMember("Sam");

        _library.Lend(book.Id, member.Id);
        Assert.False(_library.IsAvailable(book.Id));
        Assert.Throws<LibraryException>(() => _library.Lend(book.Id, member.Id));

        _library.Return(book.Id);
        Assert.True(_library.IsAvailable(book.Id));
    }

    [Fact]
    public void Lend_EnforcesLoanLimit()
    {
        var member = _library.AddMember("Sam");
        for (var i = 0; i < LibraryService.MaxLoansPerMember; i++)
            _library.Lend(AddBook($"isbn-{i}").Id, member.Id);

        var extra = AddBook("extra");
        Assert.Throws<LibraryException>(() => _library.Lend(extra.Id, member.Id));
    }

    [Fact]
    public void Loan_IsOverdueOnlyAfterDueDate()
    {
        var book = AddBook();
        _library.Lend(book.Id, _library.AddMember("Sam").Id);

        _clock.Now = _clock.Now.AddDays(LibraryService.LoanDays);
        Assert.Empty(_library.OverdueLoans());

        _clock.Now = _clock.Now.AddDays(1);
        Assert.Single(_library.OverdueLoans());
    }

    [Fact]
    public void JsonStore_RoundTripsData()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");
        try
        {
            new LibraryService(new JsonLibraryStore(path)).AddBook("Emma", "Jane Austen", "2");
            var reloaded = new LibraryService(new JsonLibraryStore(path));
            Assert.Equal("Emma", Assert.Single(reloaded.Books).Title);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
