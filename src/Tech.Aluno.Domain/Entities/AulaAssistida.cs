using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.DomainObjects;

namespace Tech.Aluno.Domain.Entities
{
    public class AulaAssistida : Entity, IAggregateRoot
    {

        public Guid MatriculaCursoId { get; private set; }
        public Guid AulaId { get; set; }
        public DateTime? DataTermino { get; set; }

        public AulaAssistida()
        {
            
        }

        public AulaAssistida(Guid matriculaCursoId, Guid aulaId, DateTime? dataTermino)
        {
            MatriculaCursoId = matriculaCursoId;
            AulaId = aulaId;
            DataTermino = dataTermino;
        }


        public override string ToString()
        {
            string conclusao = DataTermino.HasValue ? $"(Término em {DataTermino:dd/MM/yyyy})" : "(Em andamento)";
            return $" {conclusao}";
        }
    }
}
