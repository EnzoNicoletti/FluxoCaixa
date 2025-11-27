using System.ComponentModel.DataAnnotations;

namespace FluxoCaixa.Models
{
    public class ContaFinanceira
    {
        public int ContaFinanceiraId { get; set; }
        [Required]
        [StringLength(50)]
        public string? Nome { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        public decimal Saldo { get; set; }
    }
}
