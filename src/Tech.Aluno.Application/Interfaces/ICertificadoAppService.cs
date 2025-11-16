using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Application.ViewModel;

namespace Tech.Aluno.Application.Interfaces
{
    public interface ICertificadoAppService
    {
        Task<Guid> CadastrarCertificadoAsync(Guid MatriculaId);


    }
}
