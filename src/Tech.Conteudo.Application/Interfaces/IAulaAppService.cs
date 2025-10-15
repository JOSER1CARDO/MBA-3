using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.ViewModel;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Application.Interfaces
{
    public interface IAulaAppService
    {
        Task<Guid> CadastrarAulaAsync(AulaViewModel dto);
        Task AtualizarAulaAsync(Guid aulaId, AtualizaAulaViewModel dto);
        Task<AulaDto> ObterPorIdAsync(Guid aulaId);
        Task<IEnumerable<AulaDto>> ObterTodosAsync();
    }
}
