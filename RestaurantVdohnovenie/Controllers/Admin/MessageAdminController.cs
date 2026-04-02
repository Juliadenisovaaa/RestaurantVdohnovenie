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
    public class MessageAdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MessageAdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/MessageAdmin
        public async Task<IActionResult> Index()
        {
            var messages = await _context.ContactMessages
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            return View("~/Views/Admin/MessageAdmin/Index.cshtml", messages);
        }

        // GET: /Admin/MessageAdmin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var message = await _context.ContactMessages
                .FirstOrDefaultAsync(m => m.Id == id);
            if (message == null)
            {
                return NotFound();
            }

            // Отмечаем как прочитанное
            if (!message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return View("~/Views/Admin/MessageAdmin/Details.cshtml", message);
        }

        // POST: /Admin/MessageAdmin/MarkAsRead/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
            // Жесткая ссылка
            return Redirect("/Admin/MessageAdmin");
        }

        // POST: /Admin/MessageAdmin/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                _context.ContactMessages.Remove(message);
                await _context.SaveChangesAsync();
            }
            // Жесткая ссылка
            return Redirect("/Admin/MessageAdmin");
        }
    }
}