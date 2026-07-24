using System.ComponentModel.DataAnnotations;
 
namespace Login.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Insira um email válido.")]
        public string Email { get; set; } = string.Empty;

          [Required(ErrorMessage = "A confirmação de e-mail é obrigatória.")]
        [EmailAddress(ErrorMessage = "Insira um e-mail com formato válido.")]
        [Compare("Email", ErrorMessage = "Os e-mails não coincidem.")]
        [Display(Name = "Confirmar E-mail")]
        public string ConfirmEmail { get; set; } = string.Empty;
  
          [Required(ErrorMessage = "A password é obrigatória.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
 
        [Required(ErrorMessage = "A confirmação é obrigatória.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "As passwords não coincidem.")]
        [Display(Name = "Confirmar Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}