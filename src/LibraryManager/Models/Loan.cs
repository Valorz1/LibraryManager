namespace LibraryManager.Models;

public class Loan
{
    public int BookId { get; init; }
    public int MemberId { get; init; }
    public DateOnly LoanedOn { get; init; }
    public DateOnly DueOn { get; init; }
    public DateOnly? ReturnedOn { get; set; }

    public bool IsActive => ReturnedOn is null;
    public bool IsOverdue(DateOnly today) => IsActive && today > DueOn;
}
