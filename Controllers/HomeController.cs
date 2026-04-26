using Bukuroshet.Data;
using Bukuroshet.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Bukuroshet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext db,
                              UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ── Sanitizim bazik — heq HTML tags dhe bën trim ─────────────────────
        private static string Sanitize(string? input, int maxLen = 500)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var s = input.Trim();
            s = Regex.Replace(s, "<.*?>", string.Empty);   // heq HTML tags
            s = s.Replace("&", "&amp;").Replace("\"", "&quot;");
            if (s.Length > maxLen) s = s[..maxLen];
            return s;
        }

        // ── FAQJA KRYESORE ────────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            ViewBag.Caretakers = await _db.Caretakers
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.Rating)
                .ToListAsync();

            ViewBag.Animals = await _db.Animals
                .Where(a => !a.IsAdopted)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            ViewBag.Reviews = await _db.Reviews
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .ToListAsync();

            var avg = await _db.Reviews.AverageAsync(r => (double?)r.Rating);
            ViewBag.AvgRating = avg.HasValue ? Math.Round(avg.Value, 1) : 0.0;
            ViewBag.ReviewsCount = await _db.Reviews.CountAsync();

            return View();
        }

        // ── DËRGO REZERVIM ────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitBooking(BookingRequest booking)
        {
            // Sanitizim
            booking.FullName = Sanitize(booking.FullName, 100);
            booking.Email = Sanitize(booking.Email, 150);
            booking.Phone = Sanitize(booking.Phone, 20);
            booking.PetName = Sanitize(booking.PetName, 100);
            booking.Message = Sanitize(booking.Message, 500);

            // Validim
            if (string.IsNullOrWhiteSpace(booking.FullName) ||
                string.IsNullOrWhiteSpace(booking.Email) ||
                string.IsNullOrWhiteSpace(booking.Phone) ||
                string.IsNullOrWhiteSpace(booking.PetName))
            {
                TempData["BookingError"] = "Ju lutem plotësoni të gjitha fushat e detyrueshme!";
                return RedirectToAction(nameof(Index));
            }

            if (!Regex.IsMatch(booking.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                TempData["BookingError"] = "Emaili nuk është i vlefshëm!";
                return RedirectToAction(nameof(Index));
            }

            if (booking.StartDate < DateTime.Today)
            {
                TempData["BookingError"] = "Data e fillimit nuk mund të jetë në të kaluarën!";
                return RedirectToAction(nameof(Index));
            }

            if (booking.EndDate <= booking.StartDate)
            {
                TempData["BookingError"] = "Data e mbarimit duhet të jetë pas datës së fillimit!";
                return RedirectToAction(nameof(Index));
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                booking.UserId = user?.Id;
            }

            booking.CreatedAt = DateTime.Now;
            booking.Status = BookingStatus.Pending;
            _db.BookingRequests.Add(booking);
            await _db.SaveChangesAsync();

            TempData["Success"] = "✅ Kërkesa juaj u dërgua me sukses!";
            return RedirectToAction(nameof(Index));
        }

        // ── DËRGO ADOPTIM ─────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitAdoption(AdoptionRequest adoption)
        {
            // Sanitizim
            adoption.FullName = Sanitize(adoption.FullName, 100);
            adoption.Email = Sanitize(adoption.Email, 150);
            adoption.Phone = Sanitize(adoption.Phone, 20);
            adoption.Address = Sanitize(adoption.Address, 200);
            adoption.Reason = Sanitize(adoption.Reason, 1000);

            // Validim
            if (string.IsNullOrWhiteSpace(adoption.FullName) ||
                string.IsNullOrWhiteSpace(adoption.Email) ||
                string.IsNullOrWhiteSpace(adoption.Phone) ||
                string.IsNullOrWhiteSpace(adoption.Address))
            {
                TempData["AdoptionError"] = "Ju lutem plotësoni të gjitha fushat e detyrueshme!";
                return RedirectToAction(nameof(Index));
            }

            if (!Regex.IsMatch(adoption.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                TempData["AdoptionError"] = "Emaili nuk është i vlefshëm!";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(adoption.Reason) || adoption.Reason.Length < 20)
            {
                TempData["AdoptionError"] = "Ju lutem shkruani të paktën 20 karaktere për arsyen!";
                return RedirectToAction(nameof(Index));
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                adoption.UserId = user?.Id;
            }

            adoption.CreatedAt = DateTime.Now;
            adoption.Status = AdoptionStatus.Pending;
            _db.AdoptionRequests.Add(adoption);
            await _db.SaveChangesAsync();

            TempData["Success"] = "✅ Aplikimi juaj për adoptim u dërgua me sukses!";
            return RedirectToAction(nameof(Index));
        }

        // ── DËRGO REVIEW ──────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitReview(string? AuthorName,
                                                       int Rating,
                                                       string? Message)
        {
            // Sanitizim
            AuthorName = Sanitize(AuthorName, 100);
            Message = Sanitize(Message, 500);

            // Validim
            if (Rating < 1 || Rating > 5)
            {
                TempData["ReviewError"] = "Ju lutem zgjidhni vlerësimin (1-5 yje)!";
                return RedirectToAction(nameof(Index));
            }
            if (string.IsNullOrWhiteSpace(Message))
            {
                TempData["ReviewError"] = "Ju lutem shkruani mendimin tuaj!";
                return RedirectToAction(nameof(Index));
            }

            string authorName = "Anonim";
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (!string.IsNullOrWhiteSpace(user?.FullName))
                    authorName = Sanitize(user.FullName, 100);
                else if (!string.IsNullOrWhiteSpace(AuthorName))
                    authorName = AuthorName;
            }
            else if (!string.IsNullOrWhiteSpace(AuthorName))
            {
                authorName = AuthorName;
            }

            var review = new Review
            {
                AuthorName = authorName,
                Rating = Rating,
                Message = Message,
                CreatedAt = DateTime.Now
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                review.UserId = user?.Id;
            }

            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"✅ Faleminderit {review.AuthorName}! Feedback-u juaj u publikua.";
            return RedirectToAction(nameof(Index));
        }
    }
}