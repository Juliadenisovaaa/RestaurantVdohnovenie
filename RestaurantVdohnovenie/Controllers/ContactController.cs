using Microsoft.AspNetCore.Mvc;
using RestaurantVdohnovenie.Data;
using RestaurantVdohnovenie.Models;
using System.Threading.Tasks;

namespace RestaurantVdohnovenie.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Contact
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Contact/Send
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(ContactMessage message)
        {
            // Смотрим, что пришло из формы
            var form = Request.Form;

            System.Diagnostics.Debug.WriteLine("=== ДАННЫЕ ИЗ ФОРМЫ ===");
            foreach (var key in form.Keys)
            {
                System.Diagnostics.Debug.WriteLine($"{key} = {form[key]}");
            }
            System.Diagnostics.Debug.WriteLine("======================");

            System.Diagnostics.Debug.WriteLine($"Model.Name = '{message.Name}'");
            System.Diagnostics.Debug.WriteLine($"Model.Email = '{message.Email}'");
            System.Diagnostics.Debug.WriteLine($"Model.Message = '{message.Message}'");

            // Принудительно берем из формы, если модель пустая
            if (string.IsNullOrEmpty(message.Name) && form.ContainsKey("Name"))
                message.Name = form["Name"];
            if (string.IsNullOrEmpty(message.Email) && form.ContainsKey("Email"))
                message.Email = form["Email"];
            if (string.IsNullOrEmpty(message.Message) && form.ContainsKey("Message"))
                message.Message = form["Message"];

            message.SentAt = System.DateTime.Now;
            message.IsRead = false;

            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Ваше сообщение отправлено! Мы ответим вам на указанный email в течение 24 часов.";

            // Жесткая ссылка
            return Redirect("/Contact");
        }
    }
}