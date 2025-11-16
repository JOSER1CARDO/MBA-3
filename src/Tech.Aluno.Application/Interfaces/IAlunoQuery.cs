using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Application.Interfaces
{
    public interface IAlunoQuery
    {
        public  Task<MatriculaDto> EvolucaoCursoPorMatriculaAsync(Guid matriculaId);
    }
}
