
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Application.Interfaces
{
    public interface IAlunoQuery
    {
        public  Task<MatriculaDto> EvolucaoCursoPorMatriculaAsync(Guid matriculaId);
    }
}
