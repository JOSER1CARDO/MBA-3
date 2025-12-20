using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Aluno.Enum;
using Tech.Faturamento.Domain.Entities;

namespace Tech.Faturamento.Tests.Domains
{
    public class DadosPagamentoTests
    {
        private Guid MatriculaIdValido = Guid.NewGuid();

        private DadosPagamento CriarPagamentoValido()
        {
            return new DadosPagamento(
                matriculaId: MatriculaIdValido,
                statusPagamento: StatusPagamento.Pendente,
                dataPagamento: DateTime.Now,
                valor: 100.50m,
                numero: "123456789012",
                nomeTitular: "João Silva",
                validade: "12/25",
                cVV: "123"
            );
        }

        [Fact]
        public void CriarPagamentoValido_DeveCriar()
        {
            var pagamento = CriarPagamentoValido();

            Assert.Equal(MatriculaIdValido, pagamento.MatriculaId);
            Assert.Equal(StatusPagamento.Pendente, pagamento.StatusPagamento);
            Assert.Equal(100.50m, pagamento.Valor);
            Assert.Equal("123456789012", pagamento.Numero);
            Assert.Equal("João Silva", pagamento.NomeTitular);
            Assert.Equal("12/25", pagamento.Validade);
            Assert.Equal("123", pagamento.CVV);
        
        
        }

        [Theory]
        [InlineData(null, 100, "123456789012", "João Silva", "12/25", "123", "O Id da matricula não pode estar vazio")]
        [InlineData("00000000-0000-0000-0000-000000000010", 0, "123456789012", "João Silva", "12/25", "123", "O valor do ")]
        [InlineData("00000000-0000-0000-0000-000000000001", 100, "", "João Silva", "12/25", "123", "O número do cartão não pode estar vazio")]
        [InlineData("00000000-0000-0000-0000-000000000002", 100, "123", "João Silva", "12/25", "123", "O número do cartão deve ter entre 12 e 19 dígitos")]
        [InlineData("00000000-0000-0000-0000-000000000003", 100, "123456789012", "", "12/25", "123", "O nome do titular não pode estar vazio")]
        [InlineData("00000000-0000-0000-0000-000000000004", 100, "123456789012", "Jo", "12/25", "123", "O nome do titular deve ter entre 3 e 200 caracteres")]
        [InlineData("00000000-0000-0000-0000-000000000005", 100, "123456789012", "João Silva", "", "123", "A validade do cartão não pode estar vazia")]
        [InlineData("00000000-0000-0000-0000-000000000006", 100, "123456789012", "João Silva", "1", "123", "Validade deve estar no formato MM/AA ou MM/AAAA")]
        [InlineData("00000000-0000-0000-0000-000000000007", 100, "123456789012", "João Silva", "12/25", "", "O CVV não pode estar vazio")]
        [InlineData("00000000-0000-0000-0000-000000000008", 100, "123456789012", "João Silva", "12/25", "12", "O CVV deve ter entre 3 e 4 dígitos")]
        public void CriarPagamento_Invalido_DeveLancarExcecao(string matriculaIdStr, decimal valor, string numero, string nomeTitular, string validade, string cvv, string mensagemEsperada)
        {
            Guid? matriculaId = string.IsNullOrEmpty(matriculaIdStr) ? (Guid?)null : Guid.Parse(matriculaIdStr);

            var ex = Assert.Throws<DomainException>(() => new DadosPagamento(
                matriculaId: matriculaId ?? Guid.Empty,
                statusPagamento: StatusPagamento.Pendente,
                dataPagamento: DateTime.Now,
                valor: valor,
                numero: numero,
                nomeTitular: nomeTitular,
                validade: validade,
                cVV: cvv
            ));

            Assert.Contains(mensagemEsperada, ex.Message);
        }

        [Fact]
        public void Alteracoes_DeveAtualizarCampos()
        {
            var pagamento = CriarPagamentoValido();

            pagamento.AlterarValor(200.00m);
            Assert.Equal(200.00m, pagamento.Valor);

            pagamento.AlterarNumero("987654321098");
            Assert.Equal("987654321098", pagamento.Numero);

            pagamento.AlterarNomeTitular("Maria Silva");
            Assert.Equal("Maria Silva", pagamento.NomeTitular);

            pagamento.AlterarValidade("01/30");
            Assert.Equal("01/30", pagamento.Validade);

            pagamento.AlterarCVV("999");
            Assert.Equal("999", pagamento.CVV);

            pagamento.AlterarStatus(StatusPagamento.Aprovado);
            Assert.Equal(StatusPagamento.Aprovado, pagamento.StatusPagamento);
        }

        [Fact]
        public void AlterarValor_Invalido_DeveLancarExcecao()
        {
            var pagamento = CriarPagamentoValido();
            var ex = Assert.Throws<DomainException>(() => pagamento.AlterarValor(0));
            Assert.Contains("O valor do pagamento deve ser maior que zero", ex.Message);
        }

        [Fact]
        public void AlterarNumero_Invalido_DeveLancarExcecao()
        {
            var pagamento = CriarPagamentoValido();
            var ex = Assert.Throws<DomainException>(() => pagamento.AlterarNumero("123"));
            Assert.Contains("O número do cartão deve ter entre 12 e 19 dígitos", ex.Message);
        }

        [Fact]
        public void AlterarNomeTitular_Invalido_DeveLancarExcecao()
        {
            var pagamento = CriarPagamentoValido();
            var ex = Assert.Throws<DomainException>(() => pagamento.AlterarNomeTitular("Jo"));
            Assert.Contains("O nome do titular deve ter entre 3 e 200 caracteres", ex.Message);
        }

        [Fact]
        public void AlterarValidade_Invalida_DeveLancarExcecao()
        {
            var pagamento = CriarPagamentoValido();
            var ex = Assert.Throws<DomainException>(() => pagamento.AlterarValidade("1"));
            Assert.Contains("Validade deve estar no formato MM/AA ou MM/AAAA", ex.Message);
        }

        [Fact]
        public void AlterarCVV_Invalido_DeveLancarExcecao()
        {
            var pagamento = CriarPagamentoValido();
            var ex = Assert.Throws<DomainException>(() => pagamento.AlterarCVV("12"));
            Assert.Contains("O CVV deve ter entre 3 e 4 dígitos", ex.Message);
        }

        [Fact]
        public void CriarData_DeveAtualizarDataPagamento()
        {
            var pagamento = CriarPagamentoValido();
            var antes = pagamento.DataPagamento;

            pagamento.CriarData();

            Assert.True(pagamento.DataPagamento > antes);
        }

        [Fact]
        public void ToString_DeveRetornarDescricaoCorreta()
        {
            var pagamento = CriarPagamentoValido();
            var str = pagamento.ToString();

            Assert.Contains("Pagamento", str);
            Assert.Contains(pagamento.Valor.ToString(), str);
            Assert.EndsWith(pagamento.Numero.Substring(pagamento.Numero.Length - 4), str);
        }



    }
}
