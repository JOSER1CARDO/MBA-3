
using Tech.Aluno.Domain.Entities;
using Tech.Core.Data;

namespace Tech.Aluno.Domain.Interface
{
    public interface IMatriculaRepository : IRepository<Matricula>
    {
        Task AdicionarAsync(Matricula matricula);
        Task AtualizarAsync(Matricula matricula);
        Task<Matricula> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Matricula>> ObterTodosAsync();

        Task AdicionarAsync(Certificado certificado);
        Task<Certificado> ObterCertificadoPorMatriculaAsync(Guid matriculaId);

        Task<bool> CheckAlunoJaMatriculado (Guid alunoId, Guid cursoId);

    }
}
