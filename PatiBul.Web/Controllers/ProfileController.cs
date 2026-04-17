using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiBul.Data.Context;
using PatiBul.Entity.Entities;

namespace PatiBul.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly PatiBulDbContext _context;
        private readonly UserManager<User> _userManager;

        public ProfileController(PatiBulDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var user = await _userManager.FindByIdAsync(userId!);

            var dogs = await _context.Dogs
                .Where(d => d.UserId == userId)
                .ToListAsync();

            ViewBag.Dogs = dogs;

            return View(user);
        }

        // Profil sayfası
        // Profil düzenleme sayfası
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        // Profil düzenleme kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string fullName, string city, string email, string? currentPassword, string? newPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            user!.FullName = fullName;
            user.City = city;
            user.Email = email;
            user.UserName = email;

            await _userManager.UpdateAsync(user);

            if (!string.IsNullOrEmpty(currentPassword) && !string.IsNullOrEmpty(newPassword))
            {
                var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
                if (!result.Succeeded)
                {
                    TempData["Error"] = "Mevcut şifre yanlış!";
                    return View(user);
                }
            }

            TempData["Success"] = "Profiliniz güncellendi! ✅";
            return RedirectToAction(nameof(Index));
        }
    }
}