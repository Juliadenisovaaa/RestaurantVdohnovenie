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
    public class BookingAdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingAdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/BookingAdmin
        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
            return View("~/Views/Admin/BookingAdmin/Index.cshtml", bookings);
        }

        // GET: /Admin/BookingAdmin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View("~/Views/Admin/BookingAdmin/Details.cshtml", booking);
        }

        // POST: /Admin/BookingAdmin/Confirm/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                booking.Status = "Confirmed";
                await _context.SaveChangesAsync();
            }
            // Жесткая ссылка
            return Redirect("/Admin/BookingAdmin");
        }

        // POST: /Admin/BookingAdmin/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                booking.Status = "Canceled";
                await _context.SaveChangesAsync();
            }
            // Жесткая ссылка
            return Redirect("/Admin/BookingAdmin");
        }

        // POST: /Admin/BookingAdmin/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
            // Жесткая ссылка
            return Redirect("/Admin/BookingAdmin");
        }
    }
}