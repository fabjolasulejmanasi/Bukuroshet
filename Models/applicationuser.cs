using Microsoft.AspNetCore.Identity;

namespace Bukuroshet.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigacion
        public ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();
        public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}