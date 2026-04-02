using Microsoft.AspNetCore.Mvc;
using RestaurantVdohnovenie.Data;
using RestaurantVdohnovenie.Models;
using System.Threading.Tasks;

namespace RestaurantVdohnovenie.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Booking/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                booking.Status = "Pending";
                booking.CreatedAt = System.DateTime.Now;

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                // Жесткая ссылка на страницу успеха
                return Redirect("/Booking/Success");
            }

            return View(booking);
        }

        // GET: /Booking/Success
        public IActionResult Success()
        {
            return View();
        }
    }
}