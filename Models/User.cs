using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(80)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(80)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [StringLength(300)]
        [Display(Name = "Profile Picture URL")]
        public string? ProfilePictureUrl { get; set; }

        [Display(Name = "Role")]
        public UserRole Role { get; set; } = UserRole.Member;

        [Display(Name = "Member Since")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // Foreign key — every user belongs to a library
        [Required]
        public int LibraryId { get; set; }

        [ForeignKey("LibraryId")]
        public virtual Library? Library { get; set; }

        public virtual ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
        public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

        // Computed — not stored in DB
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }

    public enum UserRole
    {
        Member = 0,
        Librarian = 1,
        Admin = 2
    }
}