using System.Linq;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace Library_Management_System.Helpers
{
    public static class LibrarySettings
    {
        public static BorrowingParameter Get(ApplicationDbContext db)
        {
            var parameters = db.BorrowingParameters.FirstOrDefault();

            if (parameters == null)
            {
                parameters = new BorrowingParameter
                {
                    MaxBooksPerMember = 5,
                    LoanPeriodDays = 10,
                    RenewalDays = 7,
                    FinePerDay = 2
                };

                db.BorrowingParameters.Add(parameters);
                db.SaveChanges();
            }

            return parameters;
        }
    }
}