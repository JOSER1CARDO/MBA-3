
using Tech.Aluno.Application.ViewModel;
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Application.Interfaces
{
    public interface IMatriculaAppService
    {
        Task<Guid> CadastrarMatriculaAsync(MatriculaViewModel dto);

        Task<MatriculaDto> ObterPorIdAsync(Guid matriculaId);
    }
}
