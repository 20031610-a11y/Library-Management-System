using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [Route("Admin/[action]")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");

            ViewBag.TotalBooks = await _db.Books.CountAsync();
            ViewBag.TotalMembers = await _db.Users.CountAsync(u => u.Role == UserRole.Member);
            ViewBag.ActiveLoans = await _db.Borrows.CountAsync(b => b.Status == BorrowStatus.Active);
            ViewBag.OverdueLoans = await _db.Borrows.CountAsync(b =>
                b.Status == BorrowStatus.Active && DateTime.Now > b.DueDate);
            ViewBag.TotalFines = await _db.Borrows.SumAsync(b => b.FineAmount);
            ViewBag.RecentBorrows = await _db.Borrows
                .Include(b => b.User).Include(b => b.Book)
                .OrderByDescending(b => b.BorrowDate).Take(10).ToListAsync();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Members(string search)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");

            var users = _db.Users.Where(u => u.Role == UserRole.Member);
            if (!string.IsNullOrWhiteSpace(search))
                users = users.Where(u =>
                    u.FirstName.Contains(search) ||
                    u.LastName.Contains(search) ||
                    u.Email.Contains(search));

            ViewBag.Search = search;
            return View(await users.OrderBy(u => u.LastName).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleMember(int id)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Members", "Admin");
        }

        [HttpGet]
        public async Task<IActionResult> Loans(string filter)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");

            var loans = _db.Borrows.Include(b => b.User).Include(b => b.Book).AsQueryable();

            if (filter == "active")
                loans = loans.Where(b => b.Status == BorrowStatus.Active);
            else if (filter == "overdue")
                loans = loans.Where(b => b.Status == BorrowStatus.Active && DateTime.Now > b.DueDate);
            else if (filter == "returned")
                loans = loans.Where(b => b.Status == BorrowStatus.Returned);

            ViewBag.Filter = filter;
            return View(await loans.OrderByDescending(b => b.BorrowDate).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Reviews()
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");

            return View(await _db.Feedbacks
                .Include(f => f.User).Include(f => f.Book)
                .OrderByDescending(f => f.CreatedAt).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(int id)
        {
            if (!IsStaff()) return RedirectToAction("Login", "Account");
            var r = await _db.Feedbacks.FindAsync(id);
            if (r != null)
            {
                _db.Feedbacks.Remove(r);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Reviews", "Admin");
        }

        private bool IsStaff() =>
            HttpContext.Session.GetString("UserRole") is "Admin" or "Librarian";
    }
}