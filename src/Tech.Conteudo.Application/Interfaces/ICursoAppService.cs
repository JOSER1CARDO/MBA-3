using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.ViewModel;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Application.Interfaces
{
    public interface ICursoAppService
    {
        Task<Guid> CadastrarCursoAsync(CursoViewModel dto);
        Task AtualizarCursoAsync(Guid cursoId, AtualizaCursoViewModel dto);
        Task<CursoDto> DesativarCursoAsync(Guid cursoId);
        Task<CursoDto> AtivarCursoAsync(Guid cursoId);
        Task<CursoDto> ObterPorIdAsync(Guid cursoId);
        Task<IEnumerable<CursoDto>> ObterTodosAsync();
        Task<IEnumerable<CursoDto>> ObterAtivosAsync();
    }
}
