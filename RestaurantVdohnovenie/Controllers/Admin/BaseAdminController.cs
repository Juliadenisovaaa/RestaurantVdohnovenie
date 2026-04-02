using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantVdohnovenie.Controllers.Admin
{
    // Атрибут [Authorize] — доступ только авторизованным пользователям
    // Атрибут [Area("Admin")] — указывает, что это часть админ-зоны
    [Authorize]
    [Area("Admin")]
    public class BaseAdminController : Controller
    {
        // Базовый контроллер, от которого будут наследоваться все админ-контроллеры
    }
}