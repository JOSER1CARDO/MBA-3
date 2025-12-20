
using Tech.Aluno.Application.ViewModel;
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Application.Interfaces
{
    public interface IAlunoAppService
    {
        Task<Guid> CadastrarAlunoAsync(AlunoViewModel dto);
        Task AtualizarAlunoAsync(Guid alunoId, AtualizarAlunoViewModel dto);
        Task<AlunoDto> ObterPorIdAsync(Guid alunoId);
        Task<AlunoDto> DesativarAlunoAsync(Guid alunoId);
        Task<AlunoDto> AtivarAlunoAsync(Guid alunoId);
    }
}
