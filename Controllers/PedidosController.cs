using AMinhaPastelaria.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AMinhaPastelaria.Controllers;

public class PedidosController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return View("AcessoBloqueado");
        }

        return View(new PedidoViewModel { DataLevantamento = DateTime.Today.AddDays(1) });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Index(PedidoViewModel pedido)
    {
        if (!ModelState.IsValid)
        {
            return View(pedido);
        }

        TempData["MensagemSucesso"] = "O seu pedido foi enviado com sucesso. Entraremos em contacto para o confirmar.";
        return RedirectToAction(nameof(Index));
    }
}
