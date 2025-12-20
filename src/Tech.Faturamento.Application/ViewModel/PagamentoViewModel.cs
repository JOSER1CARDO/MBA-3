using System.ComponentModel.DataAnnotations;

namespace Tech.Faturamento.Application.ViewModel
{
    public class PagamentoViewModel
    {
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public Guid matriculaId { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero")]
        public Decimal Valor { get; set; }

        [Display(Name = "Número do Cartão")]
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [CreditCard(ErrorMessage = "Número de cartão de crédito inválido")]
        public string? NumeroCartao { get; set; }

        [Display(Name = "Nome do Titular")]
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O {0} deve ter entre {2} e {1} caracteres")]
        public string? NomeTitular { get; set; }

        [Display(Name = "Validade (MM/AA)")]
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/(\d{2})$", ErrorMessage = "O formato da {0} deve ser MM/AA")]
        public string? Validade { get; set; }

        [Display(Name = "CVV")]
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "O {0} deve ter 3 ou 4 dígitos")]
        public string? CVV { get; set; }


    }
}
