using System.ComponentModel.DataAnnotations;

namespace AMinhaPastelaria.Models;

public class ContactoViewModel
{
    [Required(ErrorMessage = "Indique o seu nome.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indique o seu e-mail.")]
    [EmailAddress(ErrorMessage = "Introduza um e-mail válido.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Introduza um número de telefone válido.")]
    [Display(Name = "Telefone (opcional)")]
    public string? Telefone { get; set; }

    [Required(ErrorMessage = "Escolha um assunto.")]
    [Display(Name = "Assunto")]
    public string Assunto { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escreva a sua mensagem.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "A mensagem deve ter entre 10 e 1000 caracteres.")]
    [Display(Name = "Mensagem")]
    public string Mensagem { get; set; } = string.Empty;
}
