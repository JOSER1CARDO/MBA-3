using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech.Core.SharedDTO.Aluno
{
    public class CertificadoDto
    {
        public Guid Id { get; set; }
        public Guid MatriculaId { get; private set; }
        public DateTime DataCertificado { get; private set; }
        public string? CertificadoPath { get; private set; }
    }
}
