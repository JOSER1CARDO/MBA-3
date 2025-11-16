

using Tech.Auth.Domain.Entities;

namespace Tech.Auth.Application.Interfaces
{
    public interface IAuthUserAppService
    {
        Task AdicionarAsync(AuthUser aluno);
    }
}
