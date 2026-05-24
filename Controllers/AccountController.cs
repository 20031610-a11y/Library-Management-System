using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagementSystem.Controllers
{
    [Route("Account/[action]")]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AccountController(ApplicationDbContext db) { _db = db; }

        // ── GET: /Account/Login ────────────────────────────────
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // ── POST: /Account/Login ───────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please enter email and password.";
                return View();
            }

            var hash = HashPassword(password);
            var user = await _db.Users.FirstOrDefaultAsync(
                u => u.Email == email && u.PasswordHash == hash && u.IsActive);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());

            if (user.Role == UserRole.Admin || user.Role == UserRole.Librarian)
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Dashboard", "Account");
        }

        // ── GET: /Account/Register ─────────────────────────────
        [HttpGet]
        public IActionResult Register() => View();

        // ── POST: /Account/Register ────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            User model, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View(model);
            }
            if (await _db.Users.AnyAsync(u => u.Email == model.Email))
            {
                ViewBag.Error = "An account with this email already exists.";
                return View(model);
            }

            model.PasswordHash = HashPassword(password);
            model.Role = UserRole.Member;
            model.LibraryId = 1;
            model.CreatedAt = DateTime.Now;
            model.IsActive = true;

            _db.Users.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Account created! Please log in.";
            return RedirectToAction("Login", "Account");
        }

        // ── GET: /Account/Dashboard ────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var borrows = await _db.Borrows
                .Include(b => b.Book)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();

            ViewBag.User = await _db.Users.FindAsync(userId);
            ViewBag.Borrows = borrows;
            ViewBag.ActiveCount = borrows.Count(b => b.Status == BorrowStatus.Active);
            ViewBag.OverdueCount = borrows.Count(b => b.IsOverdue);

            return View();
        }

        // ── GET: /Account/Logout ───────────────────────────────
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        private static string HashPassword(string p)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(p + "LibrarySalt2024");
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }
    }
}