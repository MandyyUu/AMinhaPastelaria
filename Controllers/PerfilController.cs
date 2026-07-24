using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Login.ViewModels;

namespace AMinhaPastelaria.Controllers;

[Authorize]
public class PerfilController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public PerfilController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null)
        {
            return Challenge();
        }

        return View(new PerfilViewModel
        {
            Email = user.Email ?? User.Identity?.Name ?? string.Empty,
            EmailConfirmado = user.EmailConfirmed
        });
    }
}
