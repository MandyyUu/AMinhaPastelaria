using AMinhaPastelaria.Models;
using Microsoft.AspNetCore.Mvc;

namespace AMinhaPastelaria.Controllers;

public class ContactoController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new ContactoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ContactoViewModel contacto)
    {
        if (!ModelState.IsValid)
        {
            return View(contacto);
        }

        TempData["MensagemSucesso"] = "Obrigado pela sua mensagem! Entraremos em contacto brevemente.";
        return RedirectToAction(nameof(Index));
    }
}
