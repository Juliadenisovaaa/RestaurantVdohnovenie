using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantVdohnovenie.Data;
using RestaurantVdohnovenie.Models;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantVdohnovenie.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Конструктор — получает доступ к базе данных
        public MenuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Menu
        // Выводит список всех блюд
        public async Task<IActionResult> Index(string? category)
        {
            // Получаем все блюда из базы
            var dishes = _context.Dishes.AsQueryable();

            // Если выбран фильтр по категории — применяем его
            if (!string.IsNullOrEmpty(category))
            {
                dishes = dishes.Where(d => d.Category == category);
            }

            // Получаем список всех категорий для фильтра
            ViewBag.Categories = await _context.Dishes
                .Select(d => d.Category)
                .Distinct()
                .ToListAsync();

            // Возвращаем представление со списком блюд
            return View(await dishes.ToListAsync());
        }
    }
}