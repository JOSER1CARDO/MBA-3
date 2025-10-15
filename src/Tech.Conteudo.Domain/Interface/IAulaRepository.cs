using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.Data;

namespace Tech.Conteudo.Domain.Interface
{
    public interface IAulaRepository : IRepository<Aula>
    {
        Task AdicionarAsync(Aula aula);
        Task AtualizarAsync(Aula aula);
        Task<Aula> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Aula>> ObterTodosAsync();
    }
}
