using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [Required]
        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public virtual Book? Book { get; set; }

        [Required(ErrorMessage = "Please select a rating.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        [Display(Name = "Star Rating")]
        public int Rating { get; set; }

        [StringLength(100)]
        [Display(Name = "Review Title")]
        public string? ReviewTitle { get; set; }

        [StringLength(2000)]
        [Display(Name = "Review")]
        public string? Comment { get; set; }

        [Display(Name = "Date Posted")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsApproved { get; set; } = true;

        [StringLength(1000)]
        [Display(Name = "Admin Response")]
        public string? AdminResponse { get; set; }
    }
}