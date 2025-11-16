using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Application.ViewModel;
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Application.Interfaces
{
    public interface IMatriculaAppService
    {
        Task<Guid> CadastrarMatriculaAsync(MatriculaViewModel dto);

        Task<MatriculaDto> ObterPorIdAsync(Guid matriculaId);
    }
}
