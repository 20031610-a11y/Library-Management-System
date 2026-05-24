using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class Borrow
    {
        [Key]
        public int BorrowId { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [Required]
        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public virtual Book? Book { get; set; }

        [Display(Name = "Borrow Date")]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        [Required]
        // ✅ Fixed
        
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(10);

        [Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        public BorrowStatus Status { get; set; } = BorrowStatus.Active;

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Fine Amount ($)")]
        public decimal FineAmount { get; set; } = 0;

        public bool FinePaid { get; set; } = false;

        [StringLength(500)]
        public string? Notes { get; set; }

        // Computed — not stored in DB
        [NotMapped]
        public bool IsOverdue =>
            Status == BorrowStatus.Active && DateTime.Now > DueDate;

        [NotMapped]
        public int DaysOverdue =>
            IsOverdue ? (int)(DateTime.Now - DueDate).TotalDays : 0;
    }

    public enum BorrowStatus
    {
        Active = 0,
        Returned = 1,
        Overdue = 2,
        Lost = 3
    }
}