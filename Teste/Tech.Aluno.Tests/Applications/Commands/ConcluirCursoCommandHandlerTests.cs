using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Application.Commands.ConcluirCurso;
using Tech.Aluno.Application.Interfaces;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Tests.Applications.Commands
{
    public class ConcluirCursoCommandHandlerTests
    {
        private readonly Mock<IAlunoRepository> _alunoRepositoryMock;
        private readonly Mock<IMatriculaRepository> _matriculaRepositoryMock;
        private readonly Mock<IMediatorHandler> _mediatorHandlerMock;
        private readonly Mock<IAlunoQuery> _alunoQueryMock;

        private readonly ConcluirCursoCommandHandler _handler;

        public ConcluirCursoCommandHandlerTests()
        {
            _alunoRepositoryMock = new Mock<IAlunoRepository>();
            _matriculaRepositoryMock = new Mock<IMatriculaRepository>();
            _mediatorHandlerMock = new Mock<IMediatorHandler>();
            _alunoQueryMock = new Mock<IAlunoQuery>();

            _handler = new ConcluirCursoCommandHandler(
                _alunoRepositoryMock.Object,
                _matriculaRepositoryMock.Object,
                _mediatorHandlerMock.Object,
                _alunoQueryMock.Object
            );
        }

        public async Task Handle_DeveConcluirCurso_QuandoTodosOsDadosForemValidos()
        {
            var cmd = new ConcluirCursoCommand(Guid.NewGuid(), Guid.NewGuid());
            var matriculaId = cmd.MatriculaId;

            _alunoQueryMock.Setup(q => q.EvolucaoCursoPorMatriculaAsync(matriculaId))
                .ReturnsAsync(new MatriculaDto { AulasFaltantes = 0 });

            _matriculaRepositoryMock.Setup(r => r.ObterPorIdAsync(matriculaId))
                .ReturnsAsync(new Matricula(Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, Core.SharedDTO.Aluno.Enum.StatusMatricula.PagamentoRealizado));

            _matriculaRepositoryMock.Setup(r => r.UnitOfWork.Commit())
                .ReturnsAsync(true);

            var resultado = await _handler.Handle(cmd, CancellationToken.None);

            Assert.True(resultado);

            _matriculaRepositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Matricula>()), Times.Once);
            _matriculaRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Certificado>()), Times.Once);
            _matriculaRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Once);

            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DeveRetornarFalse_QuandoComandoInvalido()
        {
            var cmd = new ConcluirCursoCommand(Guid.Empty, Guid.Empty); // inválido

            var resultado = await _handler.Handle(cmd, CancellationToken.None);

            Assert.False(resultado);

            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.AtLeastOnce);

            _matriculaRepositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Matricula>()), Times.Never);
            _matriculaRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Never);
        }

        [Fact]
        public async Task Handle_DeveFalhar_QuandoEvolucaoNaoEncontrada()
        {
            var cmd = new ConcluirCursoCommand(Guid.NewGuid(), Guid.NewGuid());

            _alunoQueryMock.Setup(q => q.EvolucaoCursoPorMatriculaAsync(cmd.MatriculaId))
                .ReturnsAsync((MatriculaDto)null);

            var resultado = await _handler.Handle(cmd, CancellationToken.None);

            Assert.False(resultado);

            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(
                It.Is<DomainNotification>(n => n.Value.Contains("Matricula não encontrado"))
            ), Times.Once);

            _matriculaRepositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Matricula>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DeveFalhar_QuandoAindaExistiremAulasFaltantes()
        {
            var cmd = new ConcluirCursoCommand(Guid.NewGuid(), Guid.NewGuid());

            _alunoQueryMock.Setup(q => q.EvolucaoCursoPorMatriculaAsync(cmd.MatriculaId))
                .ReturnsAsync(new MatriculaDto { AulasFaltantes = 3 });

            var resultado = await _handler.Handle(cmd, CancellationToken.None);

            Assert.False(resultado);

            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(
                It.Is<DomainNotification>(n => n.Value.Contains("aulas a serem concluidas", StringComparison.InvariantCultureIgnoreCase))
            ), Times.Once);

            _matriculaRepositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Matricula>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DeveFalhar_QuandoMatriculaNaoExistir()
        {
            var cmd = new ConcluirCursoCommand(Guid.NewGuid(), Guid.NewGuid());

            _alunoQueryMock.Setup(q => q.EvolucaoCursoPorMatriculaAsync(cmd.MatriculaId))
                .ReturnsAsync(new MatriculaDto { AulasFaltantes = 0 });

            _matriculaRepositoryMock.Setup(r => r.ObterPorIdAsync(cmd.MatriculaId))
                .ReturnsAsync((Matricula)null);

            var resultado = await _handler.Handle(cmd, CancellationToken.None);

            Assert.False(resultado);

            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(
                It.Is<DomainNotification>(n => n.Value.Contains("Matricula não encontrado"))
            ), Times.Once);

            _matriculaRepositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Matricula>()), Times.Never);
        }
    }
}
