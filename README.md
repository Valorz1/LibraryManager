# Library Manager

A C# console app that manages a small library's books, members and loans.

## Features
- Add, list and search books
- Add and list members
- Lend and return books (14-day loans, up to 3 books per member)
- See which loans are overdue
- Save everything to a JSON file

## Run it
You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/LibraryManager
dotnet test
```

The app saves to `library.json` in the current folder. To use a different file:

```bash
dotnet run --project src/LibraryManager -- my-library.json
```

## Project structure
| Folder | Contents |
|---|---|
| `src/LibraryManager/Models` | Books, members and loans |
| `src/LibraryManager/Services` | Library rules |
| `src/LibraryManager/Storage` | `ILibraryStore` and JSON saving |
| `src/LibraryManager/UI` | Console menu |
| `tests` | xUnit tests |

## Next steps
1. Remove books and members, and decide what happens to their loans
2. Add late fees
3. Replace JSON with SQLite and Entity Framework Core
4. Add an ASP.NET Core Web API

## What I learnt
> I have learnt about classes and properties. For example, my `Book` class has properties such as `Title`, `Author` and `Isbn`. I have also learnt how to write rules in code, such as stopping a book being lent when it is already on loan.
>
> I have used lists and LINQ. `Any` checks whether an ISBN already exists, `Where` finds books matching a search, and `Count` checks how many books a member has borrowed. The library is saved to a JSON file, and the `ILibraryStore` interface describes how to load and save it. The menu uses a `while` loop to keep running and a `switch` statement to handle each choice. For error handling, `try` and `catch` show a message instead of crashing when a rule is broken.
>
> I also learnt how to organise a project into folders for models, services, storage and the user interface. Because the service depends on an interface, tests can keep data in memory instead of using a file. Passing in a `TimeProvider` lets the tests check overdue loans without waiting for days to pass. The app saves to a temporary file first, which helps to avoid corrupting the data. I ran xUnit tests with `dotnet test` to check that the rules work.