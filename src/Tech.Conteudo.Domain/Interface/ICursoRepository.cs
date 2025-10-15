using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.Data;

namespace Tech.Conteudo.Domain.Interface
{
    public interface ICursoRepository : IRepository<Curso>
    {
        Task AdicionarAsync(Curso curso);
        Task AtualizarAsync(Curso curso);
        Task DesativarAsync(Curso curso);
        Task AtivarAsync(Curso curso);
        Task<Curso> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Curso>> ObterTodosAsync();
        Task<IEnumerable<Curso>> ObterAtivosAsync();
    }
}
