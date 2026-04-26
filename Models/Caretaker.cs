using System.ComponentModel.DataAnnotations;

namespace Bukuroshet.Models
{
    public class Caretaker
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        public decimal PricePerDay { get; set; }

        [Range(0, 5)]
        public double Rating { get; set; } = 5.0;

        [MaxLength(500)]
        public string? Description { get; set; }

        // P.sh. "Qen,Mace,Lepur"
        public string? AnimalTags { get; set; }

        public string? ImagePath { get; set; }
        public string? AvatarPath { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigacion
        public ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();

        // Helper — kthen listën e tageve
        public List<string> GetTags() =>
            string.IsNullOrEmpty(AnimalTags)
                ? new List<string>()
                : AnimalTags.Split(',').Select(t => t.Trim()).ToList();
    }
}