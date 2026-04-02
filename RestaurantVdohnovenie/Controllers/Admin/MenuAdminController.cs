using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using RestaurantVdohnovenie.Data;
using RestaurantVdohnovenie.Models;
using System.Threading.Tasks;
using System.Linq;
using System.IO;

namespace RestaurantVdohnovenie.Controllers.Admin
{
    [Authorize]
    [Area("Admin")]
    public class MenuAdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MenuAdminController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var dishes = await _context.Dishes.ToListAsync();
            return View("~/Views/Admin/MenuAdmin/Index.cshtml", dishes);
        }

        public IActionResult Create()
        {
            return View("~/Views/Admin/MenuAdmin/Create.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Dish dish, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
                    var filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    dish.ImagePath = "/images/" + fileName;
                }

                _context.Add(dish);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Блюдо успешно добавлено!";

                // ЖЕСТКАЯ ССЫЛКА
                return Redirect("/Admin/MenuAdmin");
            }
            return View("~/Views/Admin/MenuAdmin/Create.cshtml", dish);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var dish = await _context.Dishes.FindAsync(id);
            if (dish == null) return NotFound();
            return View("~/Views/Admin/MenuAdmin/Edit.cshtml", dish);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Dish dish, IFormFile? imageFile)
        {
            if (id != dish.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(dish.ImagePath))
                        {
                            var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, dish.ImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath)) System.IO.File.Delete(oldFilePath);
                        }

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                        if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
                        var filePath = Path.Combine(uploadPath, fileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }
                        dish.ImagePath = "/images/" + fileName;
                    }

                    _context.Update(dish);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Блюдо успешно обновлено!";

                    // ЖЕСТКАЯ ССЫЛКА
                    return Redirect("/Admin/MenuAdmin");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DishExists(dish.Id)) return NotFound();
                    else throw;
                }
            }
            return View("~/Views/Admin/MenuAdmin/Edit.cshtml", dish);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var dish = await _context.Dishes.FirstOrDefaultAsync(m => m.Id == id);
            if (dish == null) return NotFound();
            return View("~/Views/Admin/MenuAdmin/Delete.cshtml", dish);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish != null)
            {
                if (!string.IsNullOrEmpty(dish.ImagePath))
                {
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, dish.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
                }
                _context.Dishes.Remove(dish);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Блюдо успешно удалено!";

            // ЖЕСТКАЯ ССЫЛКА
            return Redirect("/Admin/MenuAdmin");
        }

        private bool DishExists(int id)
        {
            return _context.Dishes.Any(e => e.Id == id);
        }
    }
}