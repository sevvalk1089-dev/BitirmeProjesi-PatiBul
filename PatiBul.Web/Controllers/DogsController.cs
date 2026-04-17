using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using PatiBul.Data.Context;
using PatiBul.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PatiBul.Web.Controllers
{
    public class DogsController : Controller
    {
        private readonly PatiBulDbContext _context;
        private readonly UserManager<User> _userManager;

        public DogsController(PatiBulDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Dogs
        public async Task<IActionResult> Index(string? city, string? breed, string? gender)
        {
            var dogs = _context.Dogs.Include(d => d.User).AsQueryable();

            if (!string.IsNullOrEmpty(city))
                dogs = dogs.Where(d => d.User.City == city);

            if (!string.IsNullOrEmpty(breed))
                dogs = dogs.Where(d => d.Breed == breed);

            if (!string.IsNullOrEmpty(gender))
                dogs = dogs.Where(d => d.Gender == gender);

            ViewBag.Cities = new List<string>
            {
                "Adana","Adıyaman","Afyonkarahisar","Ağrı","Amasya","Ankara","Antalya","Artvin",
                "Aydın","Balıkesir","Bilecik","Bingöl","Bitlis","Bolu","Burdur","Bursa",
                "Çanakkale","Çankırı","Çorum","Denizli","Diyarbakır","Edirne","Elazığ","Erzincan",
                "Erzurum","Eskişehir","Gaziantep","Giresun","Gümüşhane","Hakkari","Hatay","Isparta",
                "Mersin","İstanbul","İzmir","Kars","Kastamonu","Kayseri","Kırklareli","Kırşehir",
                "Kocaeli","Konya","Kütahya","Malatya","Manisa","Kahramanmaraş","Mardin","Muğla",
                "Muş","Nevşehir","Niğde","Ordu","Rize","Sakarya","Samsun","Siirt","Sinop","Sivas",
                "Tekirdağ","Tokat","Trabzon","Tunceli","Şanlıurfa","Uşak","Van","Yozgat","Zonguldak",
                "Aksaray","Bayburt","Karaman","Kırıkkale","Batman","Şırnak","Bartın","Ardahan",
                "Iğdır","Yalova","Karabük","Kilis","Osmaniye","Düzce"
            };


            ViewBag.Breeds = new List<string>
            {
                "Alman Çoban Köpeği","Beagle","Border Collie","Boxer","Bulldog",
                "Chihuahua","Cocker Spaniel","Dalmaçyalı","Doberman","French Bulldog",
                "Golden Retriever","Husky","Kangal","Labrador Retriever","Maltese Terrier",
                "Pomeranian","Poodle","Rottweiler","Shih Tzu","Yorkshire Terrier","Diğer"
            };
            ViewBag.Genders = new List<string> { "Erkek", "Dişi" };
            ViewBag.CurrentUserId = _userManager.GetUserId(User);


            return View(await dogs.ToListAsync());
        }

        // GET: Dogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dog = await _context.Dogs
                .Include(d => d.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dog == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            ViewBag.IsFavorite = await _context.Favorites
                .AnyAsync(f => f.UserId == userId && f.DogId == id);

            return View(dog);
        }

        // GET: Dogs/Create
        [Authorize]
        public IActionResult Create()
        {
             return View();
        }

        // POST: Dogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Breed,Age,HealthStatus,Gender,LitterSize")] Dog dog, IFormFile? imageFile)
        {
            var userId = _userManager.GetUserId(User);
            dog.UserId = userId!;

            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("ImagePath");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    dog.ImagePath = "/images/" + fileName;
                }

                _context.Add(dog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(dog);
        }
        // GET: Dogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var dog = await _context.Dogs.FindAsync(id);
            if (dog == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (dog.UserId != userId) return NotFound();

            return View(dog);
        }
        // POST: Dogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Breed,Age,HealthStatus,Gender,LitterSize,UserId,ImagePath")] Dog dog, IFormFile? imageFile)
        {
            if (id != dog.Id) return NotFound();

            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    dog.ImagePath = "/images/" + fileName;
                }

                _context.Update(dog);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Profile");
            }

            return View(dog);
        }

        // GET: Dogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var dog = await _context.Dogs
                .Include(d => d.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dog == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (dog.UserId != userId) return NotFound();

            return View(dog);
        }

        // POST: Dogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dog = await _context.Dogs.FindAsync(id);
            if (dog != null)
            {
                _context.Dogs.Remove(dog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DogExists(int id)
        {
            return _context.Dogs.Any(e => e.Id == id);
        }
    }
}
