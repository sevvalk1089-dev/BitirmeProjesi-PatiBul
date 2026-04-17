using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiBul.Data.Context;
using PatiBul.Entity.Entities;

namespace PatiBul.Web.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly PatiBulDbContext _context;
        private readonly UserManager<User> _userManager;

        public FavoritesController(PatiBulDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Favori listesi
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var favorites = await _context.Favorites
                .Where(f => f.UserId == userId)
                .ToListAsync();

            // Her favori için köpek bilgisini ayrıca getir
            var dogs = new List<Dog>();
            foreach (var fav in favorites)
            {
                var dog = await _context.Dogs.FindAsync(fav.DogId);
                if (dog != null) dogs.Add(dog);
            }
            ViewBag.Dogs = dogs;


            return View("~/Views/Favories/Index.cshtml", favorites);
        }

        // Favoriye ekle
        public async Task<IActionResult> Add(int dogId)
        {
            var userId = _userManager.GetUserId(User);

            var exists = await _context.Favorites
                .AnyAsync(f => f.UserId == userId && f.DogId == dogId);

            if (!exists)
            {
                var favorite = new Favorite
                {
                    UserId = userId!,
                    DogId = dogId,
                    CreatedAt = DateTime.Now
                };
                _context.Favorites.Add(favorite);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Köpek favorilerinize eklendi! ❤️";
            }

            return RedirectToAction("Details", "Dogs", new { id = dogId });
        }

        // Favoriden çıkar
        public async Task<IActionResult> Remove(int dogId)
        {
            var userId = _userManager.GetUserId(User);

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.DogId == dogId);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", "Dogs", new { id = dogId });
        }
    }
}