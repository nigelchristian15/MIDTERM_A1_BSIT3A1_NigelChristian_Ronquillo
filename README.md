
# LibraryManagementSystem

ASP.NET Core MVC (.NET 6) - Library Management System Enhancement

## Features Implemented
- **Part 1: Add Book**
  - `BookService.CreateBookAsync(AddBookViewModel)` creates a book (auto-creates Author by name).
  - `BookController.Add` (GET + POST). Redirects to **Book/Index** on success.
- **Part 2: Delete Book**
  - `BookService.DeleteBookAsync(int id)` deletes a book (and cascade deletes copies).
  - `BookController.Delete` uses **[HttpDelete]** and returns **Ok** on success.
- **Part 3: Add Book Copies**
  - `BookCopy` entity already exists.
  - Modal (no redirection): `Book/Details` has an **Add Copy** button that opens a Bootstrap modal.
  - Modal loads `Book/AddCopyModal?bookId=ID` (partial view).
  - Posting the modal form calls `BookController.AddCopy` (POST). On success, modal closes and copies list refreshes via AJAX without a page reload.
  - Copies list is rendered by `Book/CopiesList` partial.

## Quick Start (VS 2022)
1. Open **LibraryManagementSystem.sln** (create a solution from the .csproj if needed) or open the folder in VS.
2. Ensure **.NET 6 SDK** is installed.
3. Restore packages and run.
4. The app uses **SQLite** at `app.db` and auto-creates/seed on first run.

## Notes
- Default route: `/Book/Index`.
- Seeded data: Authors (Haruki Murakami, J.K. Rowling, George Orwell), Library ("Main Library").
- No EF migrations required to start; database is created via `EnsureCreated()`.
