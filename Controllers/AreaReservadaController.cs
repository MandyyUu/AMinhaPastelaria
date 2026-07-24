using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AMinhaPastelaria.Controllers;

[Authorize]
public class AreaReservadaController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
