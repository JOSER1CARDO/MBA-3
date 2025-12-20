using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.Interfaces;
using Tech.Conteudo.Application.ViewModel;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Tests.Applications.Interfaces
{
    public class IAulaAppServiceTests
    {
        private readonly Mock<IAulaAppService> _mockService;

        public IAulaAppServiceTests()
        {
            _mockService = new Mock<IAulaAppService>();
        }

        [Fact]
        public async Task CadastrarAulaAsync_Deve_RetornarGuid()
        {
            var aulaVm = new AulaViewModel
            {
                cursoId = Guid.NewGuid(),
                Descricao = "Aula Teste",
                TempoDeAula = 50,
                OrdemAula = 1,
                url = "url-teste"
            };

            var expectedGuid = Guid.NewGuid();

            _mockService
                .Setup(s => s.CadastrarAulaAsync(aulaVm))
                .ReturnsAsync(expectedGuid);

            var result = await _mockService.Object.CadastrarAulaAsync(aulaVm);

            Assert.Equal(expectedGuid, result);
            _mockService.Verify(s => s.CadastrarAulaAsync(aulaVm), Times.Once);
        }

        [Fact]
        public async Task ObterPorIdAsync_Deve_RetornarAulaDto()
        {
            var aulaId = Guid.NewGuid();
            var aulaDto = new AulaDto
            {
                Id = aulaId,
                CursoId = Guid.NewGuid(),
                Descricao = "Aula DTO",
                TempodeAula = 60,
                OrdemAula = 1,
                Url = "url-dto"
            };

            _mockService
                .Setup(s => s.ObterPorIdAsync(aulaId))
                .ReturnsAsync(aulaDto);

            var result = await _mockService.Object.ObterPorIdAsync(aulaId);

            Assert.Equal(aulaDto.Id, result.Id);
            Assert.Equal(aulaDto.Descricao, result.Descricao);
            _mockService.Verify(s => s.ObterPorIdAsync(aulaId), Times.Once);
        }

        [Fact]
        public async Task ObterTodosAsync_Deve_RetornarLista()
        {
            var lista = new List<AulaDto>
            {
                new AulaDto { Id = Guid.NewGuid(), Descricao = "Aula 1", TempodeAula = 30, OrdemAula = 1, Url = "url1", CursoId = Guid.NewGuid() },
                new AulaDto { Id = Guid.NewGuid(), Descricao = "Aula 2", TempodeAula = 45, OrdemAula = 2, Url = "url2", CursoId = Guid.NewGuid() }
            };

            _mockService.Setup(s => s.ObterTodosAsync()).ReturnsAsync(lista);

            var result = await _mockService.Object.ObterTodosAsync();

            Assert.Equal(2, ((List<AulaDto>)result).Count);
            _mockService.Verify(s => s.ObterTodosAsync(), Times.Once);
        }

        [Fact]
        public async Task AtualizarAulaAsync_Deve_Ser_Chamado()
        {
            var aulaId = Guid.NewGuid();
            var dto = new AtualizaAulaViewModel
            {
                Id = aulaId,
                cursoId = Guid.NewGuid(),
                Descricao = "Atualiza Aula",
                TempoDeAula = 60,
                OrdemAula = 1,
                url = "url-atualiza"
            };

            _mockService.Setup(s => s.AtualizarAulaAsync(aulaId, dto)).Returns(Task.CompletedTask);

            await _mockService.Object.AtualizarAulaAsync(aulaId, dto);

            _mockService.Verify(s => s.AtualizarAulaAsync(aulaId, dto), Times.Once);
        }
    }
}
