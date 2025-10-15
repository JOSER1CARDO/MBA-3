

using Microsoft.EntityFrameworkCore;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.Data;
using Tech.Core.Messages;

namespace Tech.Conteudo.Data.Context
{
    public class ConteudoDbContext : DbContext, IUnitOfWork
    {

        public ConteudoDbContext(DbContextOptions<ConteudoDbContext> options) : base(options) { }

        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Aula> Aulas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<Event>();

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConteudoDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public async Task<bool> Commit()
        {
            return await base.SaveChangesAsync() > 0;
        }
    }
}
