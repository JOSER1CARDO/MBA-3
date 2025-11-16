using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Messages;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Core.Communication.Mediator.AlunoCommands
{
    public class RegistrarPagamentoCommand : Command
    {
        public Guid MatriculaId { get; private set; }
        public StatusPagamento StatusPagamento { get; set; }
        public DateTime DataPagamento { get; private set; }
        public decimal Valor { get; private set; }
        public string NumeroCartao { get; private set; }
        public string NomeTitularCartao { get; private set; }
        public string ValidadeCartao { get; private set; }
        public string CVVCartao { get; private set; }

        public RegistrarPagamentoCommand(Guid matriculaId, StatusPagamento statusPagamento, DateTime dataPagamento, decimal valor, string numeroCartao, string nomeTitularCartao, string validadeCartao, string cVVCartao)
        {
            DefinirRaizAgregacao(matriculaId);

            MatriculaId = matriculaId;
            StatusPagamento = statusPagamento;
            DataPagamento = dataPagamento;
            Valor = valor;
            NumeroCartao = numeroCartao;
            NomeTitularCartao = nomeTitularCartao;
            ValidadeCartao = validadeCartao;
            CVVCartao = cVVCartao;
        }


    }
}
