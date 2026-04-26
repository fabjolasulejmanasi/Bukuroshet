using Bukuroshet.Data;
using Bukuroshet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bukuroshet.Controllers
{
    [Route("api")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ApiController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET /api/caretakers
        [HttpGet("caretakers")]
        public async Task<IActionResult> GetCaretakers()
        {
            var list = await _db.Caretakers
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.Rating)
                .Select(c => new {
                    c.Id,
                    c.Name,
                    c.City,
                    c.PricePerDay,
                    c.Rating,
                    c.Description,
                    c.AnimalTags,
                    c.ImagePath,
                    c.AvatarPath
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET /api/animals
        [HttpGet("animals")]
        public async Task<IActionResult> GetAnimals()
        {
            var list = await _db.Animals
                .Where(a => !a.IsAdopted)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new {
                    a.Id,
                    a.Name,
                    a.Breed,
                    a.Age,
                    a.Gender,
                    a.Description,
                    a.ImagePath
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET /api/reviews
        [HttpGet("reviews")]
        public async Task<IActionResult> GetReviews()
        {
            var list = await _db.Reviews
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new {
                    r.Id,
                    authorName = r.AuthorName,
                    r.Rating,
                    r.Message,
                    createdAt = r.CreatedAt.ToString("MMMM yyyy")
                })
                .ToListAsync();

            return Ok(list);
        }
    }
}