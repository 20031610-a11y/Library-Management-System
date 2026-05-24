using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class BorrowingParameter
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Maximum books per member")]
        [Range(1, 50, ErrorMessage = "Must be between 1 and 50")]
        public int MaxBooksPerMember { get; set; }

        [Required]
        [Display(Name = "Default loan period (days)")]
        [Range(1, 365, ErrorMessage = "Must be between 1 and 365 days")]
        public int LoanPeriodDays { get; set; }

        [Required]
        [Display(Name = "Renewal extension (days)")]
        [Range(1, 90, ErrorMessage = "Must be between 1 and 90 days")]
        public int RenewalDays { get; set; }

        [Required]
        [Display(Name = "Fine per day overdue")]
        [Range(0, 1000, ErrorMessage = "Must be between 0 and 1000")]
        public decimal FinePerDay { get; set; }
    }
}