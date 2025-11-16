using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Application.ViewModel;
using Tech.Core.SharedDTO.Aluno;
using Tech.Core.SharedDTO.Conteudo;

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
