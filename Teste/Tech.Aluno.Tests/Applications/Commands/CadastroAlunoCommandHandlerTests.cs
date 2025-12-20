using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Application.Commands.CadastroAluno;
using Tech.Aluno.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;

namespace Tech.Aluno.Tests.Applications.Commands
{
    public class CadastroAlunoCommandHandlerTests
    {
        private readonly Mock<IAlunoRepository> _repo;
        private readonly Mock<IMediatorHandler> _mediator;
        private readonly CadastroAlunoCommandHandler _handler;

        public CadastroAlunoCommandHandlerTests()
        {
            _repo = new Mock<IAlunoRepository>();
            _mediator = new Mock<IMediatorHandler>();

            _handler = new CadastroAlunoCommandHandler(_repo.Object, _mediator.Object);
        }

        private static CadastroAlunoCommand CriarComandoValido() =>
            new CadastroAlunoCommand(
                Guid.NewGuid(),
                "José Ricardo",
                "jose@email.com",
                true,
                false,
                DateTime.Now
            );

        private static CadastroAlunoCommand CriarComandoInvalido() =>
            new CadastroAlunoCommand(
                Guid.Empty,
                "",
                "",
                true,
                false,
                default
            );

        [Fact]
        public async Task Handle_DeveCadastrarAluno_QuandoComandoValido()
        {
            var cmd = CriarComandoValido();

            _repo.Setup(r => r.UnitOfWork.Commit()).ReturnsAsync(true);

            var resultado = await _handler.Handle(cmd, CancellationToken.None);

            Assert.True(resultado);

            _repo.Verify(r => r.AdicionarAsync(It.IsAny<Tech.Aluno.Domain.Entities.Aluno>()), Times.Once);
            _repo.Verify(r => r.UnitOfWork.Commit(), Times.Once);
            _mediator.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DeveRetornarFalse_QuandoComandoInvalido()
        {
            var cmd = CriarComandoInvalido();

            var resultado = await _handler.Handle(cmd, CancellationToken.None);

            Assert.False(resultado);

            _repo.Verify(r => r.AdicionarAsync(It.IsAny<Tech.Aluno.Domain.Entities.Aluno>()), Times.Never);
            _repo.Verify(r => r.UnitOfWork.Commit(), Times.Never);
            _mediator.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.AtLeastOnce);
        }

        [Fact]
        public async Task Handle_DevePublicarNotificacoes_ParaCadaErro()
        {
            var cmd = CriarComandoInvalido();

            var validator = new CadastroAlunoCommandValidator();
            var erros = validator.Validate(cmd).Errors.Count;

            await _handler.Handle(cmd, CancellationToken.None);

            _mediator.Verify(
                m => m.PublicarNotificacao(It.IsAny<DomainNotification>()),
                Times.Exactly(erros)
            );
        }
    }
}
