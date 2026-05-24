using Library_Management_System.Helpers;
using LibraryManagementSystem.Data;
using Library_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace Library_Management_System.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        // IWebHostEnvironment tells us where wwwroot is on disk
        public BooksController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ── Index ──────────────────────────────────────────────
        public async Task<IActionResult> Index(string search, string genre)
        {
            var books = _db.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                books = books.Where(b =>
                    b.Title.Contains(search) ||
                    b.Author.Contains(search) ||
                    b.ISBN.Contains(search));

            if (!string.IsNullOrWhiteSpace(genre))
                books = books.Where(b => b.Genre == genre);

            ViewBag.Genres = await _db.Books
                .Select(b => b.Genre).Distinct().ToListAsync();
            ViewBag.Search = search;
            ViewBag.Genre = genre;

            return View(await books.OrderBy(b => b.Title).ToListAsync());
        }

        // ── Details ────────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var book = await _db.Books
                .Include(b => b.Feedbacks).ThenInclude(f => f.User)
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null) return NotFound();
            return View(book);
        }

        // ── Create GET ─────────────────────────────────────────
        public IActionResult Create()
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            return View();
        }

        // ── Create POST ────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book model, IFormFile? coverImageFile)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                // Handle file upload
                if (coverImageFile != null && coverImageFile.Length > 0)
                {
                    var imageUrl = await SaveImageFile(coverImageFile);
                    if (imageUrl == null)
                    {
                        ModelState.AddModelError("CoverImageUrl",
                            "Only JPG, PNG, GIF and WEBP files are allowed.");
                        return View(model);
                    }
                    model.CoverImageUrl = imageUrl;
                }

                model.LibraryId = 1;
                model.AvailableCopies = model.TotalCopies;
                model.DateAdded = DateTime.Now;

                _db.Books.Add(model);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Book added successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // ── Edit GET ───────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // ── Edit POST ──────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book model, IFormFile? coverImageFile)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            if (id != model.BookId) return BadRequest();

            if (ModelState.IsValid)
            {
                // Handle file upload — only replaces image if a new file is chosen
                if (coverImageFile != null && coverImageFile.Length > 0)
                {
                    var imageUrl = await SaveImageFile(coverImageFile);
                    if (imageUrl == null)
                    {
                        ModelState.AddModelError("CoverImageUrl",
                            "Only JPG, PNG, GIF and WEBP files are allowed.");
                        return View(model);
                    }

                    // Delete old image file from disk if it was a local upload
                    DeleteOldImage(model.CoverImageUrl);

                    model.CoverImageUrl = imageUrl;
                }

                model.LibraryId = 1;
                _db.Update(model);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Book updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // ── Delete GET ─────────────────────────────────────────
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // ── Delete POST ────────────────────────────────────────
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            var book = await _db.Books.FindAsync(id);
            if (book != null)
            {
                // Delete image file from disk when book is deleted
                DeleteOldImage(book.CoverImageUrl);
                _db.Books.Remove(book);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Book deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ── Borrow ─────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int bookId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var book = await _db.Books.FindAsync(bookId);
            if (book == null || book.AvailableCopies <= 0)
            {
                TempData["Error"] = "This book is not available.";
                return RedirectToAction("Details", new { id = bookId });
            }

            bool alreadyBorrowed = await _db.Borrows.AnyAsync(b =>
                b.UserId == userId && b.BookId == bookId &&
                b.Status == BorrowStatus.Active);

            if (alreadyBorrowed)
            {
                TempData["Error"] = "You already have this book borrowed.";
                return RedirectToAction("Details", new { id = bookId });
            }

            _db.Borrows.Add(new Borrow
            {
                UserId = userId.Value,
                BookId = bookId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                Status = BorrowStatus.Active
            });

            book.AvailableCopies--;
            if (book.AvailableCopies == 0)
                book.Status = BookStatus.FullyBorrowed;

            await _db.SaveChangesAsync();
            TempData["Success"] = $"You borrowed '{book.Title}'. Due: {DateTime.Now.AddDays(14):dd MMM yyyy}.";
            return RedirectToAction("Dashboard", "Account");
        }

        // ── Return ─────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int borrowId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var borrow = await _db.Borrows.Include(b => b.Book)
                .FirstOrDefaultAsync(b =>
                    b.BorrowId == borrowId && b.UserId == userId);

            if (borrow == null) return NotFound();

            borrow.ReturnDate = DateTime.Now;
            borrow.Status = BorrowStatus.Returned;
            if (borrow.IsOverdue)
                borrow.FineAmount = borrow.DaysOverdue * 0.50m;

            if (borrow.Book != null)
            {
                borrow.Book.AvailableCopies++;
                if (borrow.Book.AvailableCopies > 0)
                    borrow.Book.Status = BookStatus.Available;
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Book returned successfully.";
            return RedirectToAction("Dashboard", "Account");
        }

        // ── Add Review ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(
            int bookId, int rating, string? comment, string? reviewTitle)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            _db.Feedbacks.Add(new Feedback
            {
                UserId = userId.Value,
                BookId = bookId,
                Rating = rating,
                ReviewTitle = reviewTitle,
                Comment = comment,
                CreatedAt = DateTime.Now,
                IsApproved = true
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = "Review submitted.";
            return RedirectToAction("Details", new { id = bookId });
        }

        // ── Helper: Save uploaded image to wwwroot/images/books/ ──
        private async Task<string?> SaveImageFile(IFormFile file)
        {
            // Only allow image file types
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowed.Contains(extension))
                return null;

            // Create a unique filename so files never overwrite each other
            var uniqueName = Guid.NewGuid().ToString() + extension;

            // Build the full path on disk
            var folderPath = Path.Combine(_env.WebRootPath, "images", "books");

            // Create folder if it doesn't exist yet
            Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, uniqueName);

            // Save file to disk
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return the URL path (used as src in <img> tags)
            return $"/images/books/{uniqueName}";
        }

        // ── Helper: Delete old image file from disk ────────────
        private void DeleteOldImage(string? imageUrl)
        {
            // Only delete local files, not external URLs
            if (string.IsNullOrEmpty(imageUrl)) return;
            if (!imageUrl.StartsWith("/images/books/")) return;

            var fullPath = Path.Combine(_env.WebRootPath,
                imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        private bool IsStaff() =>
            HttpContext.Session.GetString("UserRole") is "Admin" or "Librarian";
    }
}