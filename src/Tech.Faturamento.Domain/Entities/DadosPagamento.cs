using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Faturamento.Domain.Entities
{
    public class DadosPagamento : Entity, IAggregateRoot
    {


        public Guid MatriculaId { get; set; }
        public StatusPagamento StatusPagamento { get; set; }
        public DateTime DataPagamento { get; private set; }
        public decimal Valor { get; private set; }
        public string Numero { get; private set; }
        public string NomeTitular { get; private set; }
        public string Validade { get; private set; }
        public string CVV { get; private set; }



        public DadosPagamento(Guid matriculaId, StatusPagamento statusPagamento, DateTime dataPagamento, decimal valor, string numero, string nomeTitular, string validade, string cVV)
        {
            MatriculaId = matriculaId;
            StatusPagamento = statusPagamento;
            DataPagamento = dataPagamento;
            Valor = valor;
            Numero = numero;
            NomeTitular = nomeTitular;
            Validade = validade;
            CVV = cVV;

            ValidarDadosPagamento();

        }

        public void CriarData() => DataPagamento = DateTime.Now;
        public void StatusAprovado() => StatusPagamento = StatusPagamento.Aprovado;
        public void StatusPendente() => StatusPagamento = StatusPagamento.Pendente;
        public void StatusRecusado() => StatusPagamento = StatusPagamento.Recusado;
        public void AlterarValor(decimal valor)
        {
            ValidarDadosPagamento(_valor: valor);
            Valor = valor;
        }

        public void AlterarNumero(string numero)
        {
            ValidarDadosPagamento(_numero: numero);
            Numero = numero;
        }

        public void AlterarNomeTitular(string nomeTitular)
        {
            ValidarDadosPagamento(_nomeTitular: nomeTitular);
            NomeTitular = nomeTitular;
        }

        public void AlterarValidade(string validade)
        {
            ValidarDadosPagamento(_validade: validade);
            Validade = validade;
        }

        public void AlterarCVV(string cvv)
        {
            ValidarDadosPagamento(_cvv: cvv);
            CVV = cvv;
        }

        public void AlterarStatus(StatusPagamento status)
        {
            StatusPagamento = status;
        }


        public void ValidarDadosPagamento(Guid? _matriculaId = null, decimal? _valor = null, string? _numero = null, string? _nomeTitular = null, string? _validade = null, string? _cvv = null)
        {
            var matriculaId = _matriculaId ?? MatriculaId;
            var valor = _valor ?? Valor;
            var numero = _numero ?? Numero;
            var nomeTitular = _nomeTitular ?? NomeTitular;
            var validade = _validade ?? Validade;
            var cvv = _cvv ?? CVV;

            Validacoes.ValidarSeVazio(matriculaId, "O Id da matricula não pode estar vazio");

            Validacoes.ValidarSeMenorQuee(valor, 1.0m, "O valor do pagamento deve ser maior que zero");

            Validacoes.ValidarSeVazio(numero, "O número do cartão não pode estar vazio");
            Validacoes.ValidarTamanho(numero, 12, 19, "O número do cartão deve ter entre 12 e 19 dígitos");

            Validacoes.ValidarSeVazio(nomeTitular, "O nome do titular não pode estar vazio");
            Validacoes.ValidarTamanho(nomeTitular, 3, 200, "O nome do titular deve ter entre 3 e 200 caracteres");

            Validacoes.ValidarSeVazio(validade, "A validade do cartão não pode estar vazia");
            Validacoes.ValidarTamanho(validade, 4, 7, "Validade deve estar no formato MM/AA ou MM/AAAA");

            Validacoes.ValidarSeVazio(cvv, "O CVV não pode estar vazio");
            Validacoes.ValidarTamanho(cvv, 3, 4, "O CVV deve ter entre 3 e 4 dígitos");
        }

        public override string ToString()
        {
            return $"Pagamento {StatusPagamento}, valor {Valor}, cartão final {Numero?.Substring(Math.Max(0, Numero.Length - 4))}";
        }
    }
}
