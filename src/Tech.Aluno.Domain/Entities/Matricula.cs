
using System.Runtime.CompilerServices;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Domain.Entities
{
    public class Matricula : Entity, IAggregateRoot
    {
        public Matricula(Guid cursoId, Guid alunoId, DateTime dataMatricula,  StatusMatricula status)
        {
            CursoId = cursoId;
            AlunoId = alunoId;
            DataMatricula = dataMatricula;
            Status = status;
        }

        public Guid CursoId { get; private set; }
        public Guid AlunoId { get; private set; }
        public DateTime DataMatricula { get; private set; }
        public DateTime? DataCursoConcluido { get; private set; }
        public StatusMatricula Status { get; private set; }
        public Aluno? Aluno { get; set; }
        public Certificado? Certificado { get; private set; }


        public void CriarData() => DataMatricula = DateTime.Now;
        public void CriarDataConcluido() => DataCursoConcluido = DateTime.Now;
        public void statusCancelada() => Status = StatusMatricula.Cancelada;
        public void statusPendentePagamento() => Status = StatusMatricula.PendentePagamento;
        public void statusPagamentoRealizado() => Status = StatusMatricula.PagamentoRealizado;
        public void statuConcluido() => Status = StatusMatricula.Concluido;






    }
}
