
using FluentAssertions;
using Tech.Aluno.Domain.Entities;
using Tech.Core.DomainObjects;

namespace Tech.Aluno.Tests.Domains
{
    public class AulaAssistidaTests
    {
        private readonly Guid _matriculaCursoIdValido = Guid.NewGuid();
        private readonly Guid _aulaIdValido = Guid.NewGuid();
        private readonly DateTime _dataValida = DateTime.UtcNow;

        private AulaAssistida CriarAulaAssistidaValida()
        {
            return new AulaAssistida(_matriculaCursoIdValido, _aulaIdValido, _dataValida);
        }

        [Fact]
        public void Constructor_DeveCriarAulaAssistidaValida()
        {
            var aula = CriarAulaAssistidaValida();

            aula.MatriculaCursoId.Should().Be(_matriculaCursoIdValido);
            aula.AulaId.Should().Be(_aulaIdValido);
            aula.DataTermino.Should().Be(_dataValida);
        }


        [Theory]
        [InlineData("empty", "valid", "O ID da matrícula do curso não pode estar vazio.")]
        [InlineData("valid", "empty", "O ID da aula não pode estar vazio.")]
        [InlineData("valid", "valid", "A data da matrícula é inválida.")]
        public void Constructor_DeveLancarExcecao_QuandoParametrosInvalidos(string matriculaCaso, string aulaCaso, string mensagemEsperada)
        {
            var matriculaId = matriculaCaso == "empty" ? Guid.Empty : _matriculaCursoIdValido;
            var aulaId = aulaCaso == "empty" ? Guid.Empty : _aulaIdValido;
            var data = mensagemEsperada.Contains("data") ? default(DateTime) : _dataValida;

            Action act = () => new AulaAssistida(matriculaId, aulaId, data);

            act.Should().Throw<DomainException>()
                .WithMessage(mensagemEsperada);
        }

        [Fact]
        public void AlterarAulaId_DeveAlterarComSucesso()
        {
            var aula = CriarAulaAssistidaValida();
            var novoAulaId = Guid.NewGuid();
            aula.AlterarAulaId(novoAulaId);
            aula.AulaId.Should().Be(novoAulaId);
        }

        [Fact]
        public void AlterarAulaId_DeveLancarExcecao_QuandoIdInvalido()
        {
            var aula = CriarAulaAssistidaValida();
            Action act = () => aula.AlterarAulaId(Guid.Empty);
            act.Should().Throw<DomainException>()
                .WithMessage("O ID da aula não pode estar vazio.");
        }

        [Fact]
        public void AlterarDataTermino_DeveAlterarComSucesso()
        {
            var aula = CriarAulaAssistidaValida();
            var novaData = DateTime.UtcNow.AddHours(1);
            aula.AlterarDataTermino(novaData);
            aula.DataTermino.Should().Be(novaData);
        }

        [Fact]
        public void AlterarDataTermino_DeveLancarExcecao_QuandoDataInvalida()
        {
            var aula = CriarAulaAssistidaValida();
            Action act = () => aula.AlterarDataTermino(default);
            act.Should().Throw<DomainException>()
                .WithMessage("A data da matrícula é inválida.");
        }

        [Fact]
        public void ToString_DeveRetornarFormatoEsperado()
        {
            var aula = CriarAulaAssistidaValida();
            var dataFormatada = aula.DataTermino.ToString();
            var esperado = $"mtricula {aula.MatriculaCursoId}, aula {aula.AulaId}, realizada na data {dataFormatada}";

            var resultado = aula.ToString();

            resultado.Should().Be(esperado);
        }
    }
}
