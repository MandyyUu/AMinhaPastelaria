using Microsoft.AspNetCore.Mvc;

namespace AMinhaPastelaria.Controllers;

public class ProdutosController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
