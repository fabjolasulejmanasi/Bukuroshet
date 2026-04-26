using Bukuroshet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bukuroshet.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager,
                                  SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ── LOGIN GET — kthen faqen e login-it ───────────────────────────────
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // ── LOGIN POST ────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password,
                                               string? returnUrl = null)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                TempData["AuthError"] = "Emaili nuk u gjet!";
                TempData["ShowLogin"] = true;
                return RedirectToAction("Index", "Home");
            }

            var result = await _signInManager.PasswordSignInAsync(
                user, password, isPersistent: false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Index", "Admin");

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            TempData["AuthError"] = "Fjalëkalimi është i gabuar!";
            TempData["ShowLogin"] = true;
            return RedirectToAction("Index", "Home");
        }

        // ── REGISTER GET ──────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            TempData["ShowSignup"] = true;
            return RedirectToAction("Index", "Home");
        }

        // ── REGISTER POST ─────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string fullName, string email,
                                                   string phone, string password,
                                                   string confirmPassword)
        {
            if (password != confirmPassword)
            {
                TempData["AuthError"] = "Fjalëkalimet nuk përputhen!";
                TempData["ShowSignup"] = true;
                return RedirectToAction("Index", "Home");
            }

            if (await _userManager.FindByEmailAsync(email) != null)
            {
                TempData["AuthError"] = "Ky email është i regjistruar tashmë!";
                TempData["ShowSignup"] = true;
                return RedirectToAction("Index", "Home");
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName.Trim(),
                Phone = phone?.Trim(),
                CreatedAt = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                // ✅ Shto FullName si Claim që navbar ta lexojë saktë
                await _userManager.AddClaimAsync(user, new Claim("FullName", user.FullName));
                await _userManager.AddToRoleAsync(user, "User");
                await _signInManager.SignInAsync(user, isPersistent: false);
                TempData["Success"] = $"Mirë se vini, {user.FullName.Split(' ')[0]}!";
                return RedirectToAction("Index", "Home");
            }

            TempData["AuthError"] = string.Join(" ", result.Errors.Select(e => e.Description));
            TempData["ShowSignup"] = true;
            return RedirectToAction("Index", "Home");
        }

        // ── LOGOUT ────────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // ── ACCESS DENIED ─────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult AccessDenied() => View();
    }
}