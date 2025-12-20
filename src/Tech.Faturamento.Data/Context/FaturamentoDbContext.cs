using Microsoft.EntityFrameworkCore;
using Tech.Core.Data;
using Tech.Core.Messages;
using Tech.Faturamento.Domain.Entities;

namespace Tech.Faturamento.Data.Context
{
    public class FaturamentoDbContext : DbContext, IUnitOfWork
    {
        public FaturamentoDbContext(DbContextOptions<FaturamentoDbContext> options) : base(options) { }

        public DbSet<DadosPagamento> Pagamento { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<Event>();

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FaturamentoDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public async Task<bool> Commit()
        {
            return await base.SaveChangesAsync() > 0;
        }
    }
}
