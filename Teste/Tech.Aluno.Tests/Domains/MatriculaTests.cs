using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Domain.Entities;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Tests.Domains
{
    public class MatriculaTests
    {
        private readonly Guid _cursoIdValido = Guid.NewGuid();
        private readonly Guid _alunoIdValido = Guid.NewGuid();
        private readonly DateTime _dataValida = DateTime.UtcNow;

        private Matricula CriarMatriculaValida()
        {
            return new Matricula(_cursoIdValido, _alunoIdValido, _dataValida, StatusMatricula.PendentePagamento);
        }


        [Fact]
        public void Constructor_DeveCriarMatriculaValida()
        {
            var matricula = CriarMatriculaValida();

            matricula.CursoId.Should().Be(_cursoIdValido);
            matricula.AlunoId.Should().Be(_alunoIdValido);
            matricula.DataMatricula.Should().Be(_dataValida);
            matricula.Status.Should().Be(StatusMatricula.PendentePagamento);
        }

        [Theory]
        [InlineData("empty", "valid", "valid", "O ID do curso não pode ser vazio.")]
        [InlineData("valid", "empty", "valid", "O ID do aluno não pode ser vazio.")]
        [InlineData("valid", "valid", "invalid", "A data da matrícula é inválida.")]
        public void Constructor_DeveLancarExcecao_QuandoParametrosInvalidos(string cursoIdCaso, string alunoIdCaso, string dataMatricula, string mensagemEsperada)
        {
            var cursoId = cursoIdCaso == "empty" ? Guid.Empty : _cursoIdValido;
            var alunoId = alunoIdCaso == "empty" ? Guid.Empty : _alunoIdValido;
            var data = dataMatricula == "invalid" ? default(DateTime) : _dataValida;

            Action act = () => new Matricula(cursoId, alunoId, data, StatusMatricula.PendentePagamento);

            act.Should().Throw<DomainException>()
                .WithMessage(mensagemEsperada);
        }

        [Fact]
        public void AlterarCursoId_DeveAlterarComSucesso()
        {
            var matricula = CriarMatriculaValida();
            var novoId = Guid.NewGuid();
            matricula.AlterarCursoId(novoId);
            matricula.CursoId.Should().Be(novoId);
        }
         
        [Fact]
        public void AlterarCursoId_DeveLancarExcecao_QuandoIdInvalido()
        {
            var matricula = CriarMatriculaValida();
            Action act = () => matricula.AlterarCursoId(Guid.Empty);
            act.Should().Throw<DomainException>()
                .WithMessage("O ID do curso não pode ser vazio.");
        }

        [Fact]
        public void AlterarAlunoId_DeveAlterarComSucesso()
        {
            var matricula = CriarMatriculaValida();
            var novoId = Guid.NewGuid();
            matricula.AlterarAlunoId(novoId);
            matricula.AlunoId.Should().Be(novoId);
        }

        [Fact]
        public void AlterarAlunoId_DeveLancarExcecao_QuandoIdInvalido()
        {
            var matricula = CriarMatriculaValida();
            Action act = () => matricula.AlterarAlunoId(Guid.Empty);
            act.Should().Throw<DomainException>()
                .WithMessage("O ID do aluno não pode ser vazio.");
        }

        [Fact]
        public void CriarData_DeveDefinirDataMatriculaParaAgora()        
        {
            var matricula = CriarMatriculaValida();
            matricula.CriarData();
            matricula.DataMatricula.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(2));
        }

        [Fact]
        public void CriarDataConcluido_DeveDefinirDataConclusao()
        {
            var matricula = CriarMatriculaValida();
            matricula.CriarDataConcluido();
            matricula.DataCursoConcluido.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(2));
        }

        [Fact]
        public void statusCancelada_DeveDefinirStatusCancelada()
        {
            var matricula = CriarMatriculaValida();
            matricula.statusCancelada();
            matricula.Status.Should().Be(StatusMatricula.Cancelada);
        }

        [Fact]
        public void statusPendentePagamento_DeveDefinirStatus()
        {
            var matricula = CriarMatriculaValida();
            matricula.statusPendentePagamento();
            matricula.Status.Should().Be(StatusMatricula.PendentePagamento);
        }

        [Fact]
        public void statusPagamentoRealizado_DeveDefinirStatus()
        {
            var matricula = CriarMatriculaValida();
            matricula.statusPagamentoRealizado();
            matricula.Status.Should().Be(StatusMatricula.PagamentoRealizado);
        }

        [Fact]
        public void statuConcluido_DeveDefinirStatus()
        {
            var matricula = CriarMatriculaValida();
            matricula.statuConcluido();
            matricula.Status.Should().Be(StatusMatricula.Concluido);
        }

        [Fact]
        public void ToString_DeveRetornarFormatoEsperado()
        {
            var matricula = CriarMatriculaValida();
            var dataFormatada = matricula.DataMatricula.ToString();
            var esperado = $"mtricula com aluno{matricula.AlunoId}, curso {matricula.CursoId}, realizada na data {dataFormatada}, com status{matricula.Status}";

            var resultado = matricula.ToString();
            resultado.Should().Be(esperado);
        }





    }
}
