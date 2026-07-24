using System.ComponentModel.DataAnnotations;

namespace AMinhaPastelaria.Models;

public class PedidoViewModel
{
    [Required(ErrorMessage = "Escolha um produto.")]
    [Display(Name = "Produto")]
    public string Produto { get; set; } = string.Empty;

    [Range(1, 50, ErrorMessage = "Indique uma quantidade entre 1 e 50.")]
    [Display(Name = "Quantidade")]
    public int Quantidade { get; set; } = 1;

    [Required(ErrorMessage = "Indique a data pretendida para levantamento.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de levantamento")]
    public DateTime? DataLevantamento { get; set; }

    [StringLength(500, ErrorMessage = "As observações não podem ultrapassar 500 caracteres.")]
    [Display(Name = "Observações (opcional)")]
    public string? Observacoes { get; set; }
}
