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
        //incluir os dbsets para as models do sistemas que irao se tornar tabelas no banco de dados
        public DbSet<Contas> Contas { get; set; }
        public DbSet<TipoConta> TipoContas { get; set; }
        public DbSet<Movimentacao> Movimentacao { get; set; }

        // sobrescrever o metodo onmodelcreating
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            //Configurações adicionais de mapeamento podem ser feitas aqui
        }
        public DbSet<FluxoCaixa.Models.ContaFinanceira> ContaFinanceira { get; set; } = default!;
    }
}
