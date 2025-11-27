using System.ComponentModel.DataAnnotations;

namespace FluxoCaixa.Models
{
    public class TipoConta
    {
        public int TipoContaId { get; set; }
        [Display(Name = "Tipo da Conta")]
        public string? Tipo { get; set; }
    }
}
