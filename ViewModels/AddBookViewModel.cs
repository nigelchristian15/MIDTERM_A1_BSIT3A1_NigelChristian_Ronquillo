
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.ViewModels
{
    public class AddBookViewModel
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(13)]
        public string? Isbn { get; set; }

        public int? PublishedYear { get; set; }

        public string? Description { get; set; }

        [Required]
        public string AuthorName { get; set; } = string.Empty;

        [Required]
        public int LibraryId { get; set; }
    }

    public class AddBookCopyViewModel
    {
        [Required]
        public int BookId { get; set; }

        [Url]
        public string? CoverImageUrl { get; set; }

        [MaxLength(50)]
        public string? Condition { get; set; }

        [MaxLength(100)]
        public string? Source { get; set; }
    }
}
