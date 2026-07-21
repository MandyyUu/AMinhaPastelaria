using Microsoft.AspNetCore.Mvc;

namespace AMinhaPastelaria.Controllers;

public class SobreController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
