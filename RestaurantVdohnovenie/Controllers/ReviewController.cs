using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantVdohnovenie.Data;
using RestaurantVdohnovenie.Models;
using System.Threading.Tasks;

namespace RestaurantVdohnovenie.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Review
        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(reviews);
        }

        // POST: /Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (ModelState.IsValid)
            {
                review.IsApproved = false; // Ждем подтверждения
                review.CreatedAt = DateTime.Now;
                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Спасибо за отзыв! Он будет опубликован после проверки.";
                // Жесткая ссылка
                return Redirect("/Review");
            }
            // Жесткая ссылка
            return Redirect("/Review");
        }
    }
}