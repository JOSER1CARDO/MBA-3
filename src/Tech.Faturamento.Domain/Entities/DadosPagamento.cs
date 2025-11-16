using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Faturamento.Domain.Entities
{
    public class DadosPagamento : Entity, IAggregateRoot
    {
        public Guid MatriculaId { get; set; }
        public DadosCartao DadosDoCartao { get; set; }
        public StatusPagamento StatusPagamento { get; set; }
        public DateTime DataPagamento { get; private set; }
        public decimal Valor { get; private set; }





        public void CriarData() => DataPagamento = DateTime.Now;
        public void StatusAprovado() => StatusPagamento = StatusPagamento.Aprovado;
        public void StatusPendente() => StatusPagamento = StatusPagamento.Pendente;
        public void StatusRecusado() => StatusPagamento = StatusPagamento.Recusado;
    }
}
