using Microsoft.EntityFrameworkCore;
using SQLitePCL;
using Tech.Conteudo.Data.Context;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Data;

namespace Tech.Conteudo.Data.Repositories
{
    public class CursoRepository : ICursoRepository
    {

        private readonly ConteudoDbContext _context;

        public CursoRepository(ConteudoDbContext context)
        {
            _context = context;
        }
        public IUnitOfWork UnitOfWork => _context;


        public async Task AdicionarAsync(Curso curso)
        {
            await _context.Cursos.AddAsync(curso);
        }

        public async Task AtualizarAsync(Curso curso)
        {
            _context.Cursos.Update(curso);
            await Task.CompletedTask;
        }

        public async Task DesativarAsync(Curso curso)
        {
            curso.Desativar();
            _context.Cursos.Update(curso);
            await Task.CompletedTask;
        }

        public async Task AtivarAsync(Curso curso)
        {
            curso.Ativar();
            _context.Cursos.Update(curso);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Curso>> ObterAtivosAsync()
        {
            return await _context.Cursos
                .AsNoTracking()
                .Include(c => c.Aulas)
                .Where(c => c.Ativo)
                .ToListAsync();
        }

        public async Task<Curso> ObterPorIdAsync(Guid id)
        {
            return await _context.Cursos
                .Include(c => c.Aulas)
                .FirstOrDefaultAsync(c => c.Id == id);
        }


        public async Task<IEnumerable<Curso>> ObterTodosAsync()
        {
            return await _context.Cursos.AsNoTracking().Include(c => c.Aulas).ToListAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
