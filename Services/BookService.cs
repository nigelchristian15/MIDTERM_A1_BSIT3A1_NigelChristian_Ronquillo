
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _db;
        public BookService(ApplicationDbContext db) => _db = db;

        public async Task<List<Book>> GetAllAsync()
        {
            return await _db.Books
                .Include(b => b.Author)
                .Include(b => b.Library)
                .Include(b => b.Copies)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _db.Books
                .Include(b => b.Author)
                .Include(b => b.Library)
                .Include(b => b.Copies)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Book> CreateBookAsync(AddBookViewModel vm)
        {
            // Find or create author by name
            var author = await _db.Authors.FirstOrDefaultAsync(a => a.Name == vm.AuthorName);
            if (author == null)
            {
                author = new Author { Name = vm.AuthorName };
                _db.Authors.Add(author);
                await _db.SaveChangesAsync();
            }

            var book = new Book
            {
                Title = vm.Title,
                Isbn = vm.Isbn,
                PublishedYear = vm.PublishedYear,
                Description = vm.Description,
                AuthorId = author.Id,
                LibraryId = vm.LibraryId
            };
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return book;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _db.Books.Include(b => b.Copies).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return false;
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<BookCopy> AddCopyAsync(AddBookCopyViewModel vm)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == vm.BookId);
            if (book == null) throw new InvalidOperationException("Book not found.");

            var copy = new BookCopy
            {
                BookId = vm.BookId,
                CoverImageUrl = vm.CoverImageUrl,
                Condition = vm.Condition,
                Source = vm.Source
            };
            _db.BookCopies.Add(copy);
            await _db.SaveChangesAsync();
            return copy;
        }
    }
}
