using System.ComponentModel.DataAnnotations;

namespace Bukuroshet.Models
{
    public class BookingRequest
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string PetName { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [MaxLength(500)]
        public string? Message { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // FK
        public int? CaretakerId { get; set; }
        public Caretaker? Caretaker { get; set; }

        // FK opsional (nëse është i kyçur)
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }

    public enum BookingStatus
    {
        Pending,
        Approved,
        Rejected,
        Done
    }
}