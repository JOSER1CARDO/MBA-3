using FluentAssertions;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tech.Aluno.Application.Commands.Matricular;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;
using Xunit;

namespace Tech.Aluno.Tests.Applications.Commands
{
    public class MatricularAlunoCommandHandlerTests
    {
        private readonly Mock<IMatriculaRepository> _matriculaRepositoryMock = new();
        private readonly Mock<IAlunoRepository> _alunoRepositoryMock = new();
        private readonly Mock<ICursoRepository> _cursoRepositoryMock = new();
        private readonly Mock<IMediatorHandler> _mediatorHandlerMock = new();

        private MatricularAlunoCommandHandler CriarHandler() =>
            new(_matriculaRepositoryMock.Object, _mediatorHandlerMock.Object,
                _cursoRepositoryMock.Object, _alunoRepositoryMock.Object);

        private Domain.Entities.Aluno CriarAluno(bool ativo = true) =>
            new(Guid.NewGuid(), "José Ricardo", "email@email.com", ativo, false,DateTime.Now);

        private Curso CriarCurso(bool ativo = true) =>
            new Curso("Curso Teste", "Descrição do curso", ativo, DateTime.Now, 45);

        [Fact]
        public async Task Handle_AlunoNaoEncontrado_DevePublicarNotificacaoERetornarFalse()
        {
            var handler = CriarHandler();
            var comando = new MatricularAlunoCommand(Guid.NewGuid(), Guid.NewGuid());

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Domain.Entities.Aluno)null);

            var resultado = await handler.Handle(comando, CancellationToken.None);

            resultado.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value == "Aluno não encontrado.")), Times.Once);
        }

        [Fact]
        public async Task Handle_AlunoInativo_DevePublicarNotificacaoERetornarFalse()
        {
            var handler = CriarHandler();
            var alunoId = Guid.NewGuid();
            var comando = new MatricularAlunoCommand(Guid.NewGuid(), alunoId);

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(alunoId))
                .ReturnsAsync(CriarAluno(ativo: false));

            _cursoRepositoryMock.Setup(c => c.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(CriarCurso());

            _matriculaRepositoryMock.Setup(m => m.CheckAlunoJaMatriculado(It.IsAny<Guid>(), It.IsAny<Guid>()))
                .ReturnsAsync(false);

            var resultado = await handler.Handle(comando, CancellationToken.None);

            resultado.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value.Contains("Aluno inativo"))), Times.Once);
        }

        [Fact]
        public async Task Handle_CursoNaoEncontrado_DevePublicarNotificacaoERetornarFalse()
        {
            var handler = CriarHandler();
            var cursoId = Guid.NewGuid();
            var alunoId = Guid.NewGuid();
            var comando = new MatricularAlunoCommand(cursoId, alunoId);

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(alunoId))
                .ReturnsAsync(CriarAluno());

            _cursoRepositoryMock.Setup(c => c.ObterPorIdAsync(cursoId))
                .ReturnsAsync((Curso)null);

            var resultado = await handler.Handle(comando, CancellationToken.None);

            resultado.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value == "Curso não encontrado.")), Times.Once);
        }

        [Fact]
        public async Task Handle_CursoInativo_DevePublicarNotificacaoERetornarFalse()
        {
            // Aluno ativo
            var aluno = CriarAluno(true);

            // Curso inativo
            var curso = CriarCurso(false);

            var handler = CriarHandler();
            var comando = new MatricularAlunoCommand(curso.Id, aluno.Id);

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(aluno.Id))
                .ReturnsAsync(aluno);

            _cursoRepositoryMock.Setup(c => c.ObterPorIdAsync(curso.Id))
                .ReturnsAsync(curso);

            _matriculaRepositoryMock.Setup(m => m.CheckAlunoJaMatriculado(aluno.Id, curso.Id))
                .ReturnsAsync(false);

            var resultado = await handler.Handle(comando, CancellationToken.None);

            resultado.Should().BeFalse();

            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value.Contains("inativos"))), Times.Once);
        }

        [Fact]
        public async Task Handle_AlunoJaMatriculado_DevePublicarNotificacaoERetornarFalse()
        {
            var handler = CriarHandler();
            var cursoId = Guid.NewGuid();
            var alunoId = Guid.NewGuid();
            var comando = new MatricularAlunoCommand(cursoId, alunoId);

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(alunoId))
                .ReturnsAsync(CriarAluno());

            _cursoRepositoryMock.Setup(c => c.ObterPorIdAsync(cursoId))
                .ReturnsAsync(CriarCurso());

            _matriculaRepositoryMock.Setup(m => m.CheckAlunoJaMatriculado(alunoId, cursoId))
                .ReturnsAsync(true);

            var resultado = await handler.Handle(comando, CancellationToken.None);

            resultado.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value.Contains("já matriculado"))), Times.Once);
        }

        [Fact]
        public async Task Handle_DeveMatricularComSucesso()
        {
            var handler = CriarHandler();
            var cursoId = Guid.NewGuid();
            var alunoId = Guid.NewGuid();
            var comando = new MatricularAlunoCommand(cursoId, alunoId);

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(alunoId))
                .ReturnsAsync(CriarAluno());

            _cursoRepositoryMock.Setup(c => c.ObterPorIdAsync(cursoId))
                .ReturnsAsync(CriarCurso());

            _matriculaRepositoryMock.Setup(m => m.CheckAlunoJaMatriculado(alunoId, cursoId))
                .ReturnsAsync(false);

            _matriculaRepositoryMock.Setup(m => m.AdicionarAsync(It.IsAny<Matricula>()))
                .Returns(Task.CompletedTask);

            _matriculaRepositoryMock.Setup(m => m.UnitOfWork.Commit())
                .ReturnsAsync(true);

            var resultado = await handler.Handle(comando, CancellationToken.None);

            resultado.Should().BeTrue();
            _matriculaRepositoryMock.Verify(m => m.AdicionarAsync(It.IsAny<Matricula>()), Times.Once);
            _matriculaRepositoryMock.Verify(m => m.UnitOfWork.Commit(), Times.Once);
        }
    }
}
