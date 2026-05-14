using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Library
    {
        [Key]
        public int LibraryId { get; set; }

        [Required(ErrorMessage = "Library name is required.")]
        [StringLength(150)]
        [Display(Name = "Library Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Address { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        [Display(Name = "Contact Phone")]
        public string? ContactPhone { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Loan Duration (days)")]
        public int LoanDurationDays { get; set; } = 14;

        [Display(Name = "Fine Per Day ($)")]
        public decimal FinePerDay { get; set; } = 0.50m;

        [Display(Name = "Max Items Per Member")]
        public int MaxItemsPerMember { get; set; } = 5;

        // Navigation — one library has many books and users
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}