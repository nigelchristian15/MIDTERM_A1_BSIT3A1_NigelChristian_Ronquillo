
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(13)]
        public string? Isbn { get; set; }

        public int? PublishedYear { get; set; }

        public string? Description { get; set; }

        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        public int LibraryId { get; set; }
        public Library? Library { get; set; }

        public List<BookCopy> Copies { get; set; } = new();
    }

    public class BookCopy
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }

        [Url]
        public string? CoverImageUrl { get; set; }

        [MaxLength(50)]
        public string? Condition { get; set; }

        [MaxLength(100)]
        public string? Source { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }

    public class Author
    {
        public int Id { get; set; }
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public List<Book> Books { get; set; } = new();
    }

    public class Library
    {
        public int Id { get; set; }
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public List<Book> Books { get; set; } = new();
    }

    public class AppUser
    {
        public int Id { get; set; }
        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;
    }
}
