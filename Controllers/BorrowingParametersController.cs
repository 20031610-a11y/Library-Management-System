using LibraryManagementSystem.Data;
using Library_Management_System.Helpers;
using Library_Management_System.Models;
using LibraryManagementSystem.Data;
using Library_Management_System.Helpers;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;

namespace Library_Management_System.Controllers
{
    public class BorrowingParametersController : Controller
    {
        private readonly ApplicationDbContext db;

        // Constructor injection — ASP.NET Core provides the DbContext
        public BorrowingParametersController(ApplicationDbContext context)
        {
            db = context;
        }

        // Admin-only gate
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (HttpContext.Session.GetString("UserRole") == null ||
                (HttpContext.Session.GetString("UserRole") != "Admin" &&
                 HttpContext.Session.GetString("UserRole") != "Librarian"))
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }

            base.OnActionExecuting(filterContext);
        }

        // GET: BorrowingParameters
        public IActionResult Index()
        {
            var parameters = LibrarySettings.Get(db);
            return View(parameters);
        }

        // GET: BorrowingParameters/Edit
        public IActionResult Edit()
        {
            var parameters = LibrarySettings.Get(db);
            return View(parameters);
        }

        // POST: BorrowingParameters/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BorrowingParameter model)
        {
            if (ModelState.IsValid)
            {
                var existing = LibrarySettings.Get(db);
                existing.MaxBooksPerMember = model.MaxBooksPerMember;
                existing.LoanPeriodDays = model.LoanPeriodDays;
                existing.RenewalDays = model.RenewalDays;
                existing.FinePerDay = model.FinePerDay;
                db.SaveChanges();

                TempData["Success"] = "Borrowing parameters updated successfully.";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // POST: BorrowingParameters/CalculateFine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CalculateFine(DateTime dueDate, DateTime returnDate)
        {
            var parameters = LibrarySettings.Get(db);

            int lateDays = 0;
            decimal fine = 0;

            if (returnDate.Date > dueDate.Date)
            {
                lateDays = (returnDate.Date - dueDate.Date).Days;
                fine = lateDays * parameters.FinePerDay;
            }

            ViewBag.DueDate = dueDate.ToShortDateString();
            ViewBag.ReturnDate = returnDate.ToShortDateString();
            ViewBag.LateDays = lateDays;
            ViewBag.Fine = fine;
            ViewBag.Calculated = true;

            return View("Index", parameters);
        }
    }
}