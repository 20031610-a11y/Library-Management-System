using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Each DbSet = one table in the database
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Borrow> Borrows { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Library> Libraries { get; set; }
        public DbSet<BorrowingParameter> BorrowingParameters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Library).WithMany(l => l.Books)
                .HasForeignKey(b => b.LibraryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Library).WithMany(l => l.Users)
                .HasForeignKey(u => u.LibraryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Borrow>()
                .HasOne(b => b.User).WithMany(u => u.Borrows)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Borrow>()
                .HasOne(b => b.Book).WithMany(b => b.Borrows)
                .HasForeignKey(b => b.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.User).WithMany(u => u.Feedbacks)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Book).WithMany(b => b.Feedbacks)
                .HasForeignKey(f => f.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // Decimal precision
            modelBuilder.Entity<Library>()
                .Property(l => l.FinePerDay).HasColumnType("decimal(6,2)");
            modelBuilder.Entity<Borrow>()
                .Property(b => b.FineAmount).HasColumnType("decimal(10,2)");

            // Unique email index
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email).IsUnique();

            // ── Seed Data (starter records) ──────────────────────
            modelBuilder.Entity<Library>().HasData(new Library
            {
                LibraryId = 1,
                Name = "City Central Library",
                Location = "Sydney CBD",
                Address = "123 George Street, Sydney NSW 2000",
                ContactEmail = "admin@citylibrary.com",
                ContactPhone = "02 9000 1234",
                Description = "Main branch of the city library network.",
                LoanDurationDays = 14,
                FinePerDay = 0.50m,
                MaxItemsPerMember = 5
            });

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@library.com",
                    PasswordHash = Hash("Admin123!"),
                    Role = UserRole.Admin,
                    LibraryId = 1,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new User
                {
                    UserId = 2,
                    FirstName = "Sarah",
                    LastName = "Jones",
                    Email = "sarah@library.com",
                    PasswordHash = Hash("Lib123!"),
                    Role = UserRole.Librarian,
                    LibraryId = 1,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 1,
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    ISBN = "9780743273565",
                    Genre = "Classic Fiction",
                    Publisher = "Scribner",
                    PublicationYear = 1925,
                    TotalCopies = 5,
                    AvailableCopies = 5,
                    Status = BookStatus.Available,
                    LibraryId = 1,
                    IsFeatured = true,
                    DateAdded = new DateTime(2024, 1, 1),
                    Summary = "A story of the wealthy Jay Gatsby and his love for Daisy Buchanan.",
                    Language = "English",
                    PageCount = 180
                },
                new Book
                {
                    BookId = 2,
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    ISBN = "9780061935466",
                    Genre = "Classic Fiction",
                    Publisher = "HarperCollins",
                    PublicationYear = 1960,
                    TotalCopies = 4,
                    AvailableCopies = 4,
                    Status = BookStatus.Available,
                    LibraryId = 1,
                    IsFeatured = true,
                    DateAdded = new DateTime(2024, 1, 1),
                    Summary = "Scout Finch's father defends a Black man accused of a crime in the American South.",
                    Language = "English",
                    PageCount = 336
                },
                new Book
                {
                    BookId = 3,
                    Title = "1984",
                    Author = "George Orwell",
                    ISBN = "9780451524935",
                    Genre = "Dystopian Fiction",
                    Publisher = "Signet Classic",
                    PublicationYear = 1949,
                    TotalCopies = 6,
                    AvailableCopies = 6,
                    Status = BookStatus.Available,
                    LibraryId = 1,
                    IsFeatured = true,
                    DateAdded = new DateTime(2024, 1, 1),
                    Summary = "A chilling dystopia about totalitarian government surveillance.",
                    Language = "English",
                    PageCount = 328
                }
            );
        }

        private static string Hash(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password + "LibrarySalt2024");
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }
    }
}