using System.ComponentModel.DataAnnotations;
 
namespace Login.ViewModels
{
    public class VerifyCodeViewModel
    {
        [Required]
        public string Email { get; set; } = string.Empty;
 
        [Required(ErrorMessage = "O código de verificação é obrigatório.")]
        [Display(Name = "Código de Verificação")]
        public string Code { get; set; } = string.Empty;
    }
}