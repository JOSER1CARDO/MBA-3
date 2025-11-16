

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tech.Auth.Domain.Entities;
using Tech.Core.Data;
using Tech.Core.Messages;

namespace Tech.Auth.Data.Context
{
    public class AuthDbContext : IdentityDbContext, IUnitOfWork
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

        public DbSet<AuthUser> AuthUser { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<Event>();

            // Aplica as configurações da pasta "Mappings" se houver
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuthDbContext).Assembly);

            base.OnModelCreating(modelBuilder); // ⚠️ Importante: chama o base no fim
        }

        public async Task<bool> Commit()
        {
            return await base.SaveChangesAsync() > 0;
        }
    }

}
