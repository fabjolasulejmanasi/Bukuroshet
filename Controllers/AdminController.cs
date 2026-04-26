using Bukuroshet.Data;
using System.Text.RegularExpressions;
using Bukuroshet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bukuroshet.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext db,
                               UserManager<ApplicationUser> userManager,
                               IWebHostEnvironment env)
        {
            _db = db;
            _userManager = userManager;
            _env = env;
        }


        // ── Sanitizim bazik ───────────────────────────────────────────────────
        private static string SanitizeInput(string? input, int maxLen = 500)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var s = input.Trim();
            s = Regex.Replace(s, "<.*?>", string.Empty);
            s = s.Replace("&", "&amp;").Replace("\"", "&quot;");
            if (s.Length > maxLen) s = s[..maxLen];
            return s;
        }

        // ── DASHBOARD ─────────────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalAnimals = await _db.Animals.CountAsync();
            ViewBag.TotalCaretakers = await _db.Caretakers.CountAsync();
            ViewBag.TotalBookings = await _db.BookingRequests.CountAsync();
            ViewBag.TotalAdoptions = await _db.AdoptionRequests.CountAsync();
            ViewBag.TotalReviews = await _db.Reviews.CountAsync();
            ViewBag.TotalUsers = (await _userManager.GetUsersInRoleAsync("User")).Count;
            ViewBag.PendingBookings = await _db.BookingRequests.CountAsync(b => b.Status == BookingStatus.Pending);
            ViewBag.PendingAdoptions = await _db.AdoptionRequests.CountAsync(a => a.Status == AdoptionStatus.Pending);

            var avgRating = await _db.Reviews.AverageAsync(r => (double?)r.Rating);
            ViewBag.AvgRating = avgRating.HasValue ? Math.Round(avgRating.Value, 1).ToString("0.0") : "—";

            ViewBag.RecentActivity = await _db.BookingRequests
                .Include(b => b.Caretaker)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToListAsync();

            return View();
        }

        // ══════════════════════════════════════════════════════════════════════
        // ── KAFSHËT ───────────────────────────────────────────────────────────
        // ══════════════════════════════════════════════════════════════════════

        public async Task<IActionResult> Animals()
        {
            var animals = await _db.Animals.OrderByDescending(a => a.CreatedAt).ToListAsync();
            return View(animals);
        }

        [HttpGet]
        public IActionResult CreateAnimal() => View(new Animal());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAnimal(Animal animal, IFormFile? imageFile)
        {
            animal.Name = SanitizeInput(animal.Name, 100);
            animal.Breed = SanitizeInput(animal.Breed, 100);
            animal.Age = SanitizeInput(animal.Age, 50);
            animal.Gender = SanitizeInput(animal.Gender, 20);
            animal.Description = SanitizeInput(animal.Description, 500);

            if (!ModelState.IsValid) return View(animal);

            animal.ImagePath = await SaveImage(imageFile, "animals");
            animal.CreatedAt = DateTime.Now;
            _db.Animals.Add(animal);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"{animal.Name} u shtua me sukses!";
            return RedirectToAction(nameof(Animals));
        }

        [HttpGet]
        public async Task<IActionResult> EditAnimal(int id)
        {
            var animal = await _db.Animals.FindAsync(id);
            if (animal == null) return NotFound();
            return View(animal);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAnimal(int id, Animal animal, IFormFile? imageFile)
        {
            if (id != animal.Id) return BadRequest();
            if (!ModelState.IsValid) return View(animal);

            var existing = await _db.Animals.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = animal.Name;
            existing.Breed = animal.Breed;
            existing.Age = animal.Age;
            existing.Gender = animal.Gender;
            existing.Description = animal.Description;
            existing.IsAdopted = animal.IsAdopted;

            if (imageFile != null)
                existing.ImagePath = await SaveImage(imageFile, "animals");

            await _db.SaveChangesAsync();
            TempData["Success"] = $"{animal.Name} u përditësua!";
            return RedirectToAction(nameof(Animals));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAnimal(int id)
        {
            var animal = await _db.Animals.FindAsync(id);
            if (animal != null)
            {
                _db.Animals.Remove(animal);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Kafsha u fshi!";
            }
            return RedirectToAction(nameof(Animals));
        }

        // ══════════════════════════════════════════════════════════════════════
        // ── KUJDESTARËT ───────────────────────────────────────────────────────
        // ══════════════════════════════════════════════════════════════════════

        public async Task<IActionResult> Caretakers()
        {
            var list = await _db.Caretakers.OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult CreateCaretakers() => View(new Caretaker());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCaretakers(Caretaker caretaker,
            IFormFile? imageFile, IFormFile? avatarFile, string[]? tags)
        {
            caretaker.Name = SanitizeInput(caretaker.Name, 100);
            caretaker.City = SanitizeInput(caretaker.City, 100);
            caretaker.Description = SanitizeInput(caretaker.Description, 500);

            if (!ModelState.IsValid) return View(caretaker);

            caretaker.AnimalTags = tags != null ? string.Join(",", tags) : "";
            caretaker.ImagePath = await SaveImage(imageFile, "caretakers");
            caretaker.AvatarPath = await SaveImage(avatarFile, "avatars");
            caretaker.CreatedAt = DateTime.Now;

            _db.Caretakers.Add(caretaker);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"{caretaker.Name} u shtua me sukses!";
            return RedirectToAction(nameof(Caretakers));
        }

        [HttpGet]
        public async Task<IActionResult> EditCaretaker(int id)
        {
            var c = await _db.Caretakers.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCaretaker(int id, Caretaker caretaker,
            IFormFile? imageFile, IFormFile? avatarFile, string[]? tags)
        {
            if (id != caretaker.Id) return BadRequest();
            if (!ModelState.IsValid) return View(caretaker);

            var existing = await _db.Caretakers.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = caretaker.Name;
            existing.City = caretaker.City;
            existing.PricePerDay = caretaker.PricePerDay;
            existing.Rating = caretaker.Rating;
            existing.Description = caretaker.Description;
            existing.IsActive = caretaker.IsActive;
            existing.AnimalTags = tags != null ? string.Join(",", tags) : "";

            if (imageFile != null) existing.ImagePath = await SaveImage(imageFile, "caretakers");
            if (avatarFile != null) existing.AvatarPath = await SaveImage(avatarFile, "avatars");

            await _db.SaveChangesAsync();
            TempData["Success"] = $"{caretaker.Name} u përditësua!";
            return RedirectToAction(nameof(Caretakers));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCaretaker(int id)
        {
            var c = await _db.Caretakers.FindAsync(id);
            if (c != null)
            {
                _db.Caretakers.Remove(c);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Kujdestari u fshi!";
            }
            return RedirectToAction(nameof(Caretakers));
        }

        // ══════════════════════════════════════════════════════════════════════
        // ── REZERVIMET ────────────────────────────────────════════════════════
        // ══════════════════════════════════════════════════════════════════════

        public async Task<IActionResult> Bookings()
        {
            var list = await _db.BookingRequests
                .Include(b => b.Caretaker)
                .Include(b => b.User)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
            return View(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBookingStatus(int id, BookingStatus status)
        {
            var b = await _db.BookingRequests.FindAsync(id);
            if (b != null) { b.Status = status; await _db.SaveChangesAsync(); }
            TempData["Success"] = "Statusi u ndryshua!";
            return RedirectToAction(nameof(Bookings));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var b = await _db.BookingRequests.FindAsync(id);
            if (b != null) { _db.BookingRequests.Remove(b); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Rezervimi u fshi!";
            return RedirectToAction(nameof(Bookings));
        }

        // ══════════════════════════════════════════════════════════════════════
        // ── ADOPTIMET ─────────────────────────────────────────────────────────
        // ══════════════════════════════════════════════════════════════════════

        public async Task<IActionResult> Adoptions()
        {
            var list = await _db.AdoptionRequests
                .Include(a => a.Animal)
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
            return View(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAdoptionStatus(int id, AdoptionStatus status)
        {
            var a = await _db.AdoptionRequests.FindAsync(id);
            if (a != null)
            {
                a.Status = status;
                // Nëse pranohet, shëno kafshën si të adoptuar
                if (status == AdoptionStatus.Approved)
                {
                    var animal = await _db.Animals.FindAsync(a.AnimalId);
                    if (animal != null) animal.IsAdopted = true;
                }
                await _db.SaveChangesAsync();
            }
            TempData["Success"] = "Statusi u ndryshua!";
            return RedirectToAction(nameof(Adoptions));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAdoption(int id)
        {
            var a = await _db.AdoptionRequests.FindAsync(id);
            if (a != null) { _db.AdoptionRequests.Remove(a); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Aplikimi u fshi!";
            return RedirectToAction(nameof(Adoptions));
        }

        // ══════════════════════════════════════════════════════════════════════
        // ── REVIEWS ───────────────────────────────────────────────────────────
        // ══════════════════════════════════════════════════════════════════════

        public async Task<IActionResult> Reviews()
        {
            var list = await _db.Reviews
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var r = await _db.Reviews.FindAsync(id);
            if (r != null) { _db.Reviews.Remove(r); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Review u fshi!";
            return RedirectToAction(nameof(Reviews));
        }

        // ══════════════════════════════════════════════════════════════════════
        // ── PËRDORUESIT ───────────────────────────────────────────────────────
        // ══════════════════════════════════════════════════════════════════════

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.GetUsersInRoleAsync("User");
            return View(users.OrderByDescending(u => u.CreatedAt).ToList());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null) await _userManager.DeleteAsync(user);
            TempData["Success"] = "Llogaria u fshi!";
            return RedirectToAction(nameof(Users));
        }

        // ══════════════════════════════════════════════════════════════════════
        // ── HELPER — Ruaj imazhin ─────────────────────────────────────────────
        // ══════════════════════════════════════════════════════════════════════

        private async Task<string?> SaveImage(IFormFile? file, string folder)
        {
            if (file == null || file.Length == 0) return null;

            var uploadsDir = Path.Combine(_env.WebRootPath, "images", folder);
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/images/{folder}/{fileName}";
        }
    }
}