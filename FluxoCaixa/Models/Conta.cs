using System.ComponentModel.DataAnnotations;

namespace FluxoCaixa.Models
{
    public class Conta
    {
        public int ContaId { get; set; }
        [Required(ErrorMessage = "O nome da conta é obrigatório")] // Indicando que o Campo Nome é obrigatório
        [StringLength(50, ErrorMessage = "O nome da conta não pode ter mais que 50 caracteres.")]
        [Display(Name = "Nome da Conta")]
        public string? Nome { get; set; }
        [Required(ErrorMessage = "Defina o tipo da conta")]
        [Display(Name = "Tipo da Conta")]
        public int TipoContaId { get; set; }
        public TipoConta? TipoConta { get; set; }
        [Required(ErrorMessage = "Defina o valor da conta")]
        [DataType(DataType.Currency)]
        [Display(Name = "Valor da Conta")]
        public decimal Valor { get; set; }
        [Required]
        [DataType(DataType.Date, ErrorMessage = "Informe uma data válida.")]
        [Display(Name = "Data de Validade")]
        public DateTime DataValidade { get; set; }
        public bool Pago { get; set; }
    }
}
