

using Microsoft.EntityFrameworkCore;
using Tech.Auth.Data.Context;
using Tech.Auth.Domain.Entities;
using Tech.Auth.Domain.Interface;
using Tech.Core.Data;

namespace Tech.Auth.Data.Repositories
{
    public class AuthUserRepository : IAuthUserRepository
    {
        private readonly AuthDbContext _context;

        public AuthUserRepository(AuthDbContext context)
        {
            _context = context;
        }
        public IUnitOfWork UnitOfWork => _context;


        public async Task<AuthUser> PegarPorAspNetUserIdAsync(Guid applicationUserID)
        {
            return await _context.AuthUser.AsNoTracking().FirstOrDefaultAsync(e => e.Id == applicationUserID);
        }
        public async Task<AuthUser> PegarPorEmailAsync(string email)
        {
            return await _context.AuthUser.AsNoTracking().FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task AdicionarAsync(AuthUser aula)
        {
            await _context.AuthUser.AddAsync(aula);
        }




        public void Dispose()
        {
            _context?.Dispose();
            GC.SuppressFinalize(this);
        }

    }
}
