using System.ComponentModel.DataAnnotations;

namespace Bukuroshet.Models
{
    public class AdoptionRequest
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        public bool HasPetExperience { get; set; }

        [Required, MinLength(20), MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        public AdoptionStatus Status { get; set; } = AdoptionStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // FK
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        // FK opsional
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }

    public enum AdoptionStatus
    {
        Pending,
        Approved,
        Rejected
    }
}