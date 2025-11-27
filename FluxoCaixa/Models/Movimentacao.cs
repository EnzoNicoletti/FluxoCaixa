using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FluxoCaixa.Models
{
    public class Movimentacao
    {
        public int MovimentacaoId { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Data da Movimentação")]
        public DateTime? DataMovimentacao { get; set; }
        [Required(ErrorMessage = "Defina a conta a ser usada")]
        [Display(Name = "Conta Financeira")]
        public int ContaFinanceiraId { get; set; }
        public ContaFinanceira? ContaFinanceira { get; set; }
        [Required(ErrorMessage = "Defina a conta que será paga")]
        [Display(Name = "Conta a ser paga")]
        public int ContaId { get; set; }
        public Conta? Conta { get; set; }
        [Display(Name = "Usuário")]
        public string? UsuarioId { get; set; }
        public IdentityUser? Usuario { get; set; }

    }
}
