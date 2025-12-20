using FluentAssertions;
using Moq;
using Tech.Aluno.Application.Commands.RegistrarAulaAssistida;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Tests.Applications.Commands
{
    public class RegistrarAulaAssistidaCommandHandlerTests
    {
        private readonly Mock<IMatriculaRepository> _matriculaRepositoryMock = new();
        private readonly Mock<IAlunoRepository> _alunoRepositoryMock = new();
        private readonly Mock<ICursoRepository> _cursoRepositoryMock = new();
        private readonly Mock<IAulaRepository> _aulaRepositoryMock = new();
        private readonly Mock<IMediatorHandler> _mediatorHandlerMock = new();

        private RegistrarAulaAssistidaCommandHandler CriarHandler() =>
            new(_matriculaRepositoryMock.Object, _mediatorHandlerMock.Object,
                _cursoRepositoryMock.Object, _alunoRepositoryMock.Object,
                _aulaRepositoryMock.Object);

        private Domain.Entities.Aluno CriarAluno() =>
            new(Guid.NewGuid(), "José", "email@email.com", true, false, DateTime.Now);

        private Aula CriarAula() =>
            new Aula(Guid.NewGuid() ,  "uma descricao muito doida ", 10, 4, "www.urldaaula,.com.br" );

        private Matricula CriarMatricula(StatusMatricula status) =>
            new Matricula(Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, status);

        [Fact]
        public async Task Handle_AlunoNaoEncontrado_DevePublicarNotificacaoERetornarFalse()
        {
            var handler = CriarHandler();
            var cmd = new RegistrarAulaAssistidaCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Domain.Entities.Aluno)null);

            var result = await handler.Handle(cmd, CancellationToken.None);

            result.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value.Contains("Aluno não encontrado"))), Times.Once);
        }

        [Fact]
        public async Task Handle_AulaNaoEncontrada_DevePublicarNotificacaoERetornarFalse()
        {
            var handler = CriarHandler();
            var aluno = CriarAluno();
            var cmd = new RegistrarAulaAssistidaCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(aluno);

            _aulaRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Aula)null);

            var result = await handler.Handle(cmd, CancellationToken.None);

            result.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value.Contains("aula não encontrado"))), Times.Once);
        }

        [Fact]
        public async Task Handle_MatriculaNaoEncontrada_DevePublicarNotificacaoERetornarFalse()
        {
            var handler = CriarHandler();
            var aluno = CriarAluno();
            var aula = CriarAula();
            var cmd = new RegistrarAulaAssistidaCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(aluno);

            _aulaRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(aula);

            _matriculaRepositoryMock.Setup(m => m.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Matricula)null);

            var result = await handler.Handle(cmd, CancellationToken.None);

            result.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value.Contains("matricula não encontrado"))), Times.Once);
        }

        [Fact]
        public async Task Handle_MatriculaNaoPaga_DevePublicarNotificacaoERetornarFalse()
        {
            var handler = CriarHandler();
            var aluno = CriarAluno();
            var aula = CriarAula();
            var matricula = CriarMatricula(StatusMatricula.PendentePagamento);

            var cmd = new RegistrarAulaAssistidaCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(aluno);

            _aulaRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(aula);

            _matriculaRepositoryMock.Setup(m => m.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(matricula);

            var result = await handler.Handle(cmd, CancellationToken.None);

            result.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.Is<DomainNotification>(
                n => n.Value.Contains("realizar o pagamento"))), Times.Once);
        }

        [Fact]
        public async Task Handle_DeveRegistrarAulaAssistidaComSucesso()
        {
            var handler = CriarHandler();
            var aluno = CriarAluno();
            var aula = CriarAula();
            var matricula = CriarMatricula(StatusMatricula.PagamentoRealizado);

            var cmd = new RegistrarAulaAssistidaCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

            _alunoRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(aluno);

            _aulaRepositoryMock.Setup(a => a.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(aula);

            _matriculaRepositoryMock.Setup(m => m.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(matricula);

            _alunoRepositoryMock.Setup(a => a.AdicionarAulaAssistidaAsync(It.IsAny<AulaAssistida>()))
                .Returns(Task.CompletedTask);

            _alunoRepositoryMock.Setup(a => a.UnitOfWork.Commit())
                .ReturnsAsync(true);

            var result = await handler.Handle(cmd, CancellationToken.None);

            result.Should().BeTrue();
            _alunoRepositoryMock.Verify(a => a.AdicionarAulaAssistidaAsync(It.IsAny<AulaAssistida>()), Times.Once);
            _alunoRepositoryMock.Verify(a => a.UnitOfWork.Commit(), Times.Once);
        }
    }
}
