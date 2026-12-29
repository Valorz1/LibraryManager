namespace LibraryManager.Services;

/// <summary>A rule was broken, e.g. lending a book that is already out.</summary>
public class LibraryException(string message) : Exception(message);
