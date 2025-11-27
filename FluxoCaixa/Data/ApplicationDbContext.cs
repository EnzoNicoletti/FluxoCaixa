using FluxoCaixa.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FluxoCaixa.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ContaFinanceira> ContasFinanceiras { get; set; }
        public DbSet<TipoConta> TiposContas { get; set; }
        public DbSet<Conta> Contas { get; set; }
        public DbSet<Movimentacao> Movimentacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TipoConta>().HasData(
                new TipoConta { TipoContaId = 1, Tipo = "A Pagar" },
                new TipoConta { TipoContaId = 2, Tipo = "A Receber" }
            );
        }
    }
}
