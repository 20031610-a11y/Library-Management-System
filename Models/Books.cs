using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required.")]
        [StringLength(20)]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genre is required.")]
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Publisher is required.")]
        [StringLength(150)]
        public string Publisher { get; set; } = string.Empty;

        [Required]
        [Range(1000, 2100)]
        [Display(Name = "Publication Year")]
        public int PublicationYear { get; set; }

        [StringLength(2000)]
        public string? Summary { get; set; }

        [StringLength(20)]
        public string Language { get; set; } = "English";

        [Range(1, 9999)]
        [Display(Name = "Page Count")]
        public int? PageCount { get; set; }

        [Required]
        [Range(0, 9999)]
        [Display(Name = "Total Copies")]
        public int TotalCopies { get; set; }

        [Range(0, 9999)]
        [Display(Name = "Available Copies")]
        public int AvailableCopies { get; set; }

        public BookStatus Status { get; set; } = BookStatus.Available;

        [StringLength(500)]
        [Display(Name = "Cover Image URL")]
        public string? CoverImageUrl { get; set; }

        [Display(Name = "Date Added")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        [Display(Name = "Featured")]
        public bool IsFeatured { get; set; } = false;

        [Required]
        public int LibraryId { get; set; }

        [ForeignKey("LibraryId")]
        public virtual Library? Library { get; set; }

        public virtual ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
        public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

        [NotMapped]
        public double AverageRating =>
            Feedbacks.Any() ? Feedbacks.Average(f => f.Rating) : 0;
    }

    public enum BookStatus
    {
        Available = 0,
        FullyBorrowed = 1,
        UnderMaintenance = 2,
        Decommissioned = 3
    }
}