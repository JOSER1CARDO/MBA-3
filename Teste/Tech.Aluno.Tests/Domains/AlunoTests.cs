

using FluentAssertions;
using Tech.Core.DomainObjects;

namespace Tech.Aluno.Tests.Domains
{
    public class AlunoTests
    {
        private Domain.Entities.Aluno CriarAlunoValido()
        {
            return new Domain.Entities.Aluno(
                Guid.NewGuid(),
                "José Ricardo",
                "jose@email.com",
                true,
                false,
                DateTime.Now
            );
        }

        [Fact]
        public void Construtor_DeveCriarAlunoValido()
        {
            // Act
            var data = DateTime.Now;
            var aluno = new Domain.Entities.Aluno(Guid.NewGuid(), "José", "teste@teste.com", true, false, data);

            // Assert
            aluno.Nome.Should().Be("José");
            aluno.Email.Should().Be("teste@teste.com");
            aluno.Ativo.Should().BeTrue();
            aluno.Adm.Should().BeFalse();
            aluno.DataCriacao.Should().Be(data);
        }

        [Theory]
        [InlineData("", "teste@teste.com", "O nome do aluno não pode estar vazio*")]
        [InlineData("José", "", "O email não pode estar vazio*")]
        [InlineData("José", "email@email.com", "A data de criação é inválida")]
        public void Construtor_DeveLancarErro_QuandoParametrosInvalidos(string nome,string email,string mensagemEsperada)
        {
            Action act = () => new Domain.Entities.Aluno(Guid.NewGuid(), nome, email, true, false,
                mensagemEsperada.Contains("data") ? default : DateTime.Now);
            act.Should().Throw<DomainException>()
                .WithMessage(mensagemEsperada);
        }

        [Fact]
        public void AlterarNome_DeveTrocarONome()
        {
            var aluno = CriarAlunoValido();
            aluno.AlterarNome("Ricardo");
            aluno.Nome.Should().Be("Ricardo");
        }

        [Fact]
        public void AlterarNome_DeveLancarErro_QuandoNomeInvalido()
        {
            var aluno = CriarAlunoValido();
            Action act = () => aluno.AlterarNome("");
            act.Should().Throw<DomainException>()
                .WithMessage("O nome do aluno não pode estar vazio*");
        }

        [Fact]
        public void AlterarEmail_DeveTrocarOEmail()
        {
            var aluno = CriarAlunoValido();
            aluno.AlterarEmail("novo@email.com");
            aluno.Email.Should().Be("novo@email.com");
        }

        [Fact]
        public void AlterarEmail_DeveLancarErro_QuandoEmailInvalido()
        {
            var aluno = CriarAlunoValido();
            Action act = () => aluno.AlterarEmail("");
            act.Should().Throw<DomainException>()
                .WithMessage("O email não pode estar vazio*");
        }

        [Fact]
        public void Ativar_DeveDefinirAtivoTrue()
        {
            var aluno = CriarAlunoValido();
            aluno.Ativo = false;
            aluno.Ativar();
            aluno.Ativo.Should().BeTrue();
        }

        [Fact]
        public void Desativar_DeveDefinirAtivoFalse()
        {
            var aluno = CriarAlunoValido();
            aluno.Desativar();
            aluno.Ativo.Should().BeFalse();
        }

        [Fact]
        public void DefinirAdm_DeveAlterarValorDeAdm()
        {
            var aluno = CriarAlunoValido();
            aluno.DefinirAdm(true);
            aluno.Adm.Should().BeTrue();
        }

        [Fact]
        public void CriarData_DeveAtualizarDataCriacao()
        {
            var aluno = CriarAlunoValido();
            var antigaData = aluno.DataCriacao;
            aluno.CriarData();
            aluno.DataCriacao.Should().NotBe(antigaData);
        }

        [Fact]
        public void CriarDataDeixaAMesma_DeveUsarDataInformada()
        {
            var aluno = CriarAlunoValido();
            var novaData = new DateTime(2020, 1, 1);
            aluno.CriarDataDeixaAMesma(novaData);
            aluno.DataCriacao.Should().Be(novaData);
        }

        [Fact]
        public void ToString_DeveRetornarFormatoEsperado()
        {
            var aluno = new Domain.Entities.Aluno(
                Guid.NewGuid(),
                "José",
                "j@j.com",
                true,
                false,
                new DateTime(2024, 1, 1)
            );
            var texto = aluno.ToString();
            texto.Should().Be("Aluno: José, Email: j@j.com, Ativo: True, Adm: False, Criado em: 01/01/2024 00:00:00");
        }

    }
}
