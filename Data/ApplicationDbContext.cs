
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Library> Libraries => Set<Library>();
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<BookCopy> BookCopies => Set<BookCopy>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Library)
                .WithMany(l => l.Books)
                .HasForeignKey(b => b.LibraryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookCopy>()
                .HasOne(c => c.Book)
                .WithMany(b => b.Copies)
                .HasForeignKey(c => c.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext db)
        {
            if (!db.Authors.Any())
            {
                db.Authors.AddRange(
                    new Author { Name = "Haruki Murakami" },
                    new Author { Name = "J.K. Rowling" },
                    new Author { Name = "George Orwell" }
                );
            }
            if (!db.Libraries.Any())
            {
                db.Libraries.Add(new Library { Name = "Main Library" });
            }
            db.SaveChanges();
        }
    }
}
