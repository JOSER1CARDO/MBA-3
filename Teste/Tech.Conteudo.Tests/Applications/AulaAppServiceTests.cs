using AutoMapper;
using FluentAssertions;
using Moq;
using Tech.Conteudo.Application.Services;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Tests.Applications
{
    public class AulaAppServiceTests
    {
        private readonly Mock<IAulaRepository> _aulaRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly AulaAppService _service;

        public AulaAppServiceTests()
        {
            _aulaRepositoryMock = new Mock<IAulaRepository>();
            _mapperMock = new Mock<IMapper>();
            _service = new AulaAppService(_aulaRepositoryMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task CadastrarAulaAsync_deve_adicionar_aula_e_retornar_id()
        {
            // Arrange
            var dto = new AulaViewModel { Descricao = "Teste", TempoDeAula = 2, OrdemAula = 1, url = "http://teste.com" };
            var aula = new Aula(Guid.NewGuid(), dto.Descricao, dto.TempoDeAula, dto.OrdemAula, dto.url);

            _mapperMock.Setup(m => m.Map<Aula>(dto)).Returns(aula);
            _aulaRepositoryMock.Setup(r => r.AdicionarAsync(aula)).Returns(Task.CompletedTask);
            _aulaRepositoryMock.Setup(r => r.UnitOfWork.Commit()).ReturnsAsync(true);

            // Act
            var resultado = await _service.CadastrarAulaAsync(dto);

            // Assert
            resultado.Should().Be(aula.Id);
            _aulaRepositoryMock.Verify(r => r.AdicionarAsync(aula), Times.Once);
            _aulaRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Once);
        }

        [Fact]
        public async Task AtualizarAulaAsync_deve_atualizar_aula()
        {
            // Arrange
            var dto = new AtualizaAulaViewModel { Descricao = "Atualizado", TempoDeAula = 3, OrdemAula = 2, url = "http://atualizado.com" };
            var aula = new Aula(Guid.NewGuid(), dto.Descricao, dto.TempoDeAula, dto.OrdemAula, dto.url);

            _mapperMock.Setup(m => m.Map<Aula>(dto)).Returns(aula);
            _aulaRepositoryMock.Setup(r => r.AtualizarAsync(aula)).Returns(Task.CompletedTask);
            _aulaRepositoryMock.Setup(r => r.UnitOfWork.Commit()).ReturnsAsync(true);

            // Act
            await _service.AtualizarAulaAsync(aula.Id, dto);

            // Assert
            _aulaRepositoryMock.Verify(r => r.AtualizarAsync(aula), Times.Once);
            _aulaRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Once);
        }

        [Fact]
        public async Task ObterPorIdAsync_deve_retornar_aulaDto_quando_encontrada()
        {
            // Arrange
            var aulaId = Guid.NewGuid();
            var aula = new Aula(aulaId, "Teste", 2, 1, "http://teste.com");
            var aulaDto = new AulaDto { Id = aulaId, Descricao = "Teste", TempodeAula = 2, OrdemAula = 1, Url = "http://teste.com" };

            _aulaRepositoryMock.Setup(r => r.ObterPorIdAsync(aulaId)).ReturnsAsync(aula);
            _mapperMock.Setup(m => m.Map<AulaDto>(aula)).Returns(aulaDto);

            // Act
            var resultado = await _service.ObterPorIdAsync(aulaId);

            // Assert
            resultado.Should().BeEquivalentTo(aulaDto);
            _aulaRepositoryMock.Verify(r => r.ObterPorIdAsync(aulaId), Times.Once);
        }

        [Fact]
        public async Task ObterPorIdAsync_deve_lancar_exception_quando_nao_encontrada()
        {
            // Arrange
            var aulaId = Guid.NewGuid();
            _aulaRepositoryMock.Setup(r => r.ObterPorIdAsync(aulaId)).ReturnsAsync((Aula)null);

            // Act
            Func<Task> act = async () => await _service.ObterPorIdAsync(aulaId);

            // Assert
            await act.Should().ThrowAsync<DomainException>()
                .WithMessage("Aula não encontrado");
        }

        [Fact]
        public async Task ObterTodosAsync_deve_retornar_lista_de_aulasDto()
        {
            // Arrange
            var aula1 = new Aula(Guid.NewGuid(), "Aula1", 1, 1, "http://aula1.com");
            var aula2 = new Aula(Guid.NewGuid(), "Aula2", 2, 2, "http://aula2.com");
            var aulas = new List<Aula> { aula1, aula2 };

            var aulasDto = new List<AulaDto>
            {
                new AulaDto { Id = aula1.Id, Descricao = aula1.Descricao },
                new AulaDto { Id = aula2.Id, Descricao = aula2.Descricao }
            };

            _aulaRepositoryMock.Setup(r => r.ObterTodosAsync()).ReturnsAsync(aulas);
            _mapperMock.Setup(m => m.Map<IEnumerable<AulaDto>>(aulas)).Returns(aulasDto);

            // Act
            var resultado = await _service.ObterTodosAsync();

            // Assert
            resultado.Should().BeEquivalentTo(aulasDto);
            _aulaRepositoryMock.Verify(r => r.ObterTodosAsync(), Times.Once);
        }

    }
}
