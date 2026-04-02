using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantVdohnovenie.Data;
using RestaurantVdohnovenie.Models;
using System.Threading.Tasks;
using System.Linq;

namespace RestaurantVdohnovenie.Controllers.Admin
{
    [Authorize]
    [Area("Admin")]
    public class ReviewAdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewAdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/ReviewAdmin
        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View("~/Views/Admin/ReviewAdmin/Index.cshtml", reviews);
        }

        // POST: /Admin/ReviewAdmin/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                review.IsApproved = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Отзыв опубликован!";
            }
            // Жесткая ссылка
            return Redirect("/Admin/ReviewAdmin");
        }

        // POST: /Admin/ReviewAdmin/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Отзыв удален!";
            }
            // Жесткая ссылка
            return Redirect("/Admin/ReviewAdmin");
        }
    }
}