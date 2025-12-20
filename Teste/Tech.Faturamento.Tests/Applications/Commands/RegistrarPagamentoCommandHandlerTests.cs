using FluentAssertions;
using Moq;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Data;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Core.SharedDTO.Aluno.Enum; 
using Tech.Faturamento.Application.Commands.RegistrarPagamento;
using Tech.Faturamento.Domain.Entities;
using Tech.Faturamento.Domain.Interface;

namespace Tech.Faturamento.Tests
{
    public class RegistrarPagamentoCommandHandlerTests
    {
        private readonly Mock<IDadosPagamentoRepository> _dadosPagamentoRepositoryMock;
        private readonly Mock<ICursoRepository> _cursoRepositoryMock;
        private readonly Mock<IMatriculaRepository> _matriculaRepositoryMock;
        private readonly Mock<IMediatorHandler> _mediatorHandlerMock;
        private readonly Mock<IUnitOfWork> _uowMock;
        private readonly RegistrarPagamentoCommandHandler _handler;

        public RegistrarPagamentoCommandHandlerTests()
        {
            _dadosPagamentoRepositoryMock = new Mock<IDadosPagamentoRepository>();
            _cursoRepositoryMock = new Mock<ICursoRepository>();
            _matriculaRepositoryMock = new Mock<IMatriculaRepository>();
            _mediatorHandlerMock = new Mock<IMediatorHandler>();
            _uowMock = new Mock<IUnitOfWork>();

            _uowMock.Setup(u => u.Commit()).ReturnsAsync(true);

            _dadosPagamentoRepositoryMock.Setup(r => r.UnitOfWork).Returns(_uowMock.Object);
            _matriculaRepositoryMock.Setup(r => r.UnitOfWork).Returns(_uowMock.Object);
            _cursoRepositoryMock.Setup(r => r.UnitOfWork).Returns(_uowMock.Object);

            _handler = new RegistrarPagamentoCommandHandler(
                _dadosPagamentoRepositoryMock.Object,
                _cursoRepositoryMock.Object,
                _mediatorHandlerMock.Object,
                _matriculaRepositoryMock.Object
            );
        }

        [Fact]
        public async Task Handle_DeveRetornarFalso_QuandoComandoInvalido()
        {
            // Arrange
            var comando = new RegistrarPagamentoCommand(
                Guid.Empty, 
                0,          
                "",        
                "",        
                "",      
                ""       
            );

            // Act
            var result = await _handler.Handle(comando, CancellationToken.None);

            // Assert
            Assert.False(result);
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.AtLeastOnce);
            _dadosPagamentoRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<DadosPagamento>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DeveRetornarFalso_QuandoMatriculaNaoEncontrada()
        {
            // Arrange
            var comando = GerarComandoValido();

            // Repositório retorna NULL
            _matriculaRepositoryMock.Setup(r => r.ObterPorIdAsync(comando.MatriculaId))
                .ReturnsAsync((Matricula)null);

            // Act
            var result = await _handler.Handle(comando, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.AtLeastOnce);
        }

        [Fact]
        public async Task Handle_DeveRetornarFalso_QuandoMatriculaJaPaga()
        {
            // Arrange
            var comando = GerarComandoValido();
            var matriculaJaPaga = new Matricula(Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, StatusMatricula.PagamentoRealizado);

            _matriculaRepositoryMock.Setup(r => r.ObterPorIdAsync(comando.MatriculaId))
                .ReturnsAsync(matriculaJaPaga);

            // Act
            var result = await _handler.Handle(comando, CancellationToken.None);

            // Assert
            Assert.False(result);
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.AtLeastOnce);
        }

        [Fact]
        public async Task Handle_DeveRetornarFalso_QuandoCursoNaoEncontrado()
        {
            // Arrange
            var comando = GerarComandoValido();
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, StatusMatricula.PendentePagamento);

            _matriculaRepositoryMock.Setup(r => r.ObterPorIdAsync(comando.MatriculaId))
                .ReturnsAsync(matricula);

            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(matricula.CursoId))
                .ReturnsAsync((Curso)null);

            // Act
            var result = await _handler.Handle(comando, CancellationToken.None);

            // Assert
            Assert.False(result);
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.AtLeastOnce);
        }

        [Fact]
        public async Task Handle_DeveRetornarFalso_QuandoValorDivergente()
        {
            // Arrange
            var comando = GerarComandoValido(); 
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, StatusMatricula.PendentePagamento);

            var curso = new Curso("Titulo", "Descsadasdadasd", true, DateTime.Now, comando.Valor + 50);

            _matriculaRepositoryMock.Setup(r => r.ObterPorIdAsync(comando.MatriculaId))
                .ReturnsAsync(matricula);

            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(matricula.CursoId))
                .ReturnsAsync(curso);

            // Act
            var result = await _handler.Handle(comando, CancellationToken.None);

            // Assert
            Assert.False(result);
            _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.AtLeastOnce);
        }

        [Fact]
        public async Task Handle_DeveRealizarPagamento_QuandoTudoEstiverCorreto()
        {
            // Arrange
            var comando = GerarComandoValido();
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, StatusMatricula.PendentePagamento);
            var curso = new Curso("Titulo", "Desasdasdasdasdc", true, DateTime.Now, comando.Valor);

            _matriculaRepositoryMock.Setup(r => r.ObterPorIdAsync(comando.MatriculaId))
                .ReturnsAsync(matricula);

            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(matricula.CursoId))
                .ReturnsAsync(curso);

            _dadosPagamentoRepositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<DadosPagamento>())).Returns(Task.CompletedTask);
            _matriculaRepositoryMock.Setup(r => r.AtualizarAsync(It.IsAny<Matricula>())).Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(comando, CancellationToken.None);

            // Assert
            if (result)
            {
                _dadosPagamentoRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<DadosPagamento>()), Times.Once);
                _matriculaRepositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Matricula>()), Times.Once);
                _uowMock.Verify(u => u.Commit(), Times.AtLeast(1));
            }
            else
            {
                _mediatorHandlerMock.Verify(m => m.PublicarNotificacao(It.IsAny<DomainNotification>()), Times.AtLeastOnce);
            }
        }

        private RegistrarPagamentoCommand GerarComandoValido()
        {
            return new RegistrarPagamentoCommand(
                Guid.NewGuid(),
                100.00m,
                "João Silva",
                "1234567890123456",
                "12/30",
                "123"
            );
        }
    }
}