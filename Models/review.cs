using System.ComponentModel.DataAnnotations;

namespace Bukuroshet.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string AuthorName { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required, MaxLength(500)]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // FK opsional
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }
}