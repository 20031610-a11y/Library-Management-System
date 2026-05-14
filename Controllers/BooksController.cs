using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BooksController(ApplicationDbContext db) { _db = db; }

        // Browse books with search and filter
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

        // Book detail page with reviews
        public async Task<IActionResult> Details(int id)
        {
            var book = await _db.Books
                .Include(b => b.Feedbacks).ThenInclude(f => f.User)
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null) return NotFound();
            return View(book);
        }

        // Add book form (admin/librarian only)
        public IActionResult Create()
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book model)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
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

        // Edit book form
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book model)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            if (id != model.BookId) return BadRequest();
            if (ModelState.IsValid)
            {
                model.LibraryId = 1;
                _db.Update(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Book updated.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // Delete confirmation page
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            var book = await _db.Books.FindAsync(id);
            if (book != null) { _db.Books.Remove(book); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Book deleted.";
            return RedirectToAction(nameof(Index));
        }

        // Borrow a book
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
                TempData["Error"] = "You already have this book.";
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
            if (book.AvailableCopies == 0) book.Status = BookStatus.FullyBorrowed;

            await _db.SaveChangesAsync();
            TempData["Success"] = $"You borrowed '{book.Title}'. Due: {DateTime.Now.AddDays(14):dd MMM yyyy}.";
            return RedirectToAction("Dashboard", "Account");
        }

        // Return a book
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int borrowId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var borrow = await _db.Borrows.Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.BorrowId == borrowId && b.UserId == userId);
            if (borrow == null) return NotFound();

            borrow.ReturnDate = DateTime.Now;
            borrow.Status = BorrowStatus.Returned;
            if (borrow.IsOverdue) borrow.FineAmount = borrow.DaysOverdue * 0.50m;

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

        // Submit a review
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

        private bool IsStaff() =>
            HttpContext.Session.GetString("UserRole") is "Admin" or "Librarian";
    }
}