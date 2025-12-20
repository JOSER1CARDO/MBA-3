

namespace Tech.Aluno.Application.Interfaces
{
    public interface ICertificadoAppService
    {
        Task<Guid> CadastrarCertificadoAsync(Guid MatriculaId);


    }
}
