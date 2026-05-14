using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            ViewBag.FeaturedBooks = await _db.Books
                .Where(b => b.IsFeatured && b.Status == BookStatus.Available)
                .Take(6).ToListAsync();

            ViewBag.TotalBooks = await _db.Books.CountAsync();
            ViewBag.TotalMembers = await _db.Users
                .CountAsync(u => u.Role == UserRole.Member);
            ViewBag.ActiveLoans = await _db.Borrows
                .CountAsync(b => b.Status == BorrowStatus.Active);

            return View();
        }
    }
}