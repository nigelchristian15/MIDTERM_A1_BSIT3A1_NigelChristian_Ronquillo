
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem.Services
{
    public interface IBookService
    {
        Task<Book> CreateBookAsync(AddBookViewModel vm);
        Task<bool> DeleteBookAsync(int id);
        Task<BookCopy> AddCopyAsync(AddBookCopyViewModel vm);
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
    }
}
