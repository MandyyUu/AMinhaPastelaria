using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Login.ViewModels;
using Login.Services;
 
namespace Login.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IEmailSender _emailSender;
 
        public AccountController(
            UserManager<IdentityUser> userManager, 
            SignInManager<IdentityUser> signInManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }
 
        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register() => View();
 
      // POST: /Account/Register

[HttpPost]

public async Task<IActionResult> Register(RegisterViewModel model)

{

    if (ModelState.IsValid)

    {

        var user = new IdentityUser { UserName = model.Email, Email = model.Email };

        var result = await _userManager.CreateAsync(user, model.Password);
 
        if (result.Succeeded)

        {

            // Generates a 6-digit verification code

            var random = new Random();

            var code = random.Next(100000, 999999).ToString();
 
            // Store code in TempData

            TempData[$"Code_{model.Email}"] = code;
 
            // Sends real email via SMTP

            await _emailSender.SendEmailAsync(

                model.Email, 

                "Código de Confirmação de Registo", 

                $"<h3>O seu código de verificação é: <strong>{code}</strong></h3>");
 
            return RedirectToAction("VerifyCode", new { email = model.Email });

        }
 
        foreach (var error in result.Errors)

        {

            ModelState.AddModelError(string.Empty, error.Description);

        }

    }

    return View(model);

}
 
// GET: /Account/VerifyCode

[HttpGet]

public IActionResult VerifyCode(string email)

{

    var model = new VerifyCodeViewModel { Email = email };

    return View(model);

}
 
// POST: /Account/VerifyCode

[HttpPost]

public async Task<IActionResult> VerifyCode(VerifyCodeViewModel model)

{

    if (!ModelState.IsValid) return View(model);
 
    // 1. Ler o código de validação

    var key = $"Code_{model.Email}";

    var expectedCode = TempData[key]?.ToString();
 
    // 2. IMPORTANTE: Preserva o TempData para a próxima tentativa caso o código esteja errado!

    TempData.Keep(key);
 
    // 3. Validar se o código introduzido bate certo com o esperado

    if (expectedCode != null && expectedCode == model.Code)

    {

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user != null)

        {

            user.EmailConfirmed = true;

            await _userManager.UpdateAsync(user);
 
            // Iniciar a sessão após confirmação com sucesso

            await _signInManager.SignInAsync(user, isPersistent: false);

            return RedirectToAction("Index", "Home");

        }

    }
 
    // Se o código falhou, adiciona mensagem de erro e PERMITE NOVA TENTATIVA na mesma página

    ModelState.AddModelError(string.Empty, "Código de verificação incorreto. Tente novamente.");

    return View(model);

}
 
 
        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
 
        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && !user.EmailConfirmed)
                {
                    ModelState.AddModelError(string.Empty, "Tem de confirmar o seu e-mail antes de iniciar sessão.");
                    return View(model);
                }
 
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
 
                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return LocalRedirect(returnUrl);
                    }

                    return RedirectToAction("Index", "Home");
                }
 
                ModelState.AddModelError(string.Empty, "Tentativa de login inválida.");
            }
            return View(model);
        }
 
        // POST: /Account/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
