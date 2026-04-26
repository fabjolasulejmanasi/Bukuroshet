using System.ComponentModel.DataAnnotations;

namespace Bukuroshet.Models
{
    public class Animal
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Breed { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Age { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Gender { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        public bool IsAdopted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigacion
        public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    }
}