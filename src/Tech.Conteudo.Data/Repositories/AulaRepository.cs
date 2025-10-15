using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Data.Context;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Data;

namespace Tech.Conteudo.Data.Repositories
{
    public class AulaRepository : IAulaRepository
    {
        private readonly ConteudoDbContext _context;

        public AulaRepository(ConteudoDbContext context)
        {
            _context = context;
        }
        public IUnitOfWork UnitOfWork => _context;


        public async Task AdicionarAsync(Aula aula)
        {
            await _context.Aulas.AddAsync(aula);
        }

        public async Task AtualizarAsync(Aula aula)
        {
            _context.Aulas.Update(aula);
            await Task.CompletedTask;
        }


        public async Task<Aula> ObterPorIdAsync(Guid id)
        {
            return await _context.Aulas.FindAsync(id);
        }

        public async Task<IEnumerable<Aula>> ObterTodosAsync()
        {
            return await _context.Aulas.AsNoTracking().ToListAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
