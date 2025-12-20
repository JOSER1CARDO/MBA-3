
using Tech.Auth.Domain.Entities;
using Tech.Core.Data;

namespace Tech.Auth.Domain.Interface
{
    public interface IAuthUserRepository : IRepository<AuthUser>
    {
        Task<AuthUser> PegarPorAspNetUserIdAsync(Guid applicationUserID);
        Task<AuthUser> PegarPorEmailAsync(string email);

        Task AdicionarAsync(AuthUser authUser);
    }
}
