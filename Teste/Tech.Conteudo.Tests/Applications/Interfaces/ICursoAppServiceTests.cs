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
    public class ICursoAppServiceTests
    {
        private readonly Mock<ICursoAppService> _mockService;

        public ICursoAppServiceTests()
        {
            _mockService = new Mock<ICursoAppService>();
        }

        [Fact]
        public async Task CadastrarCursoAsync_Deve_RetornarGuid()
        {
            var dto = new CursoViewModel
            {
                Titulo = "Curso Teste",
                Descricao = "Descrição Teste",
                ativo = true,
                Preco = 150m
            };

            var expectedGuid = Guid.NewGuid();

            _mockService.Setup(s => s.CadastrarCursoAsync(dto)).ReturnsAsync(expectedGuid);

            var result = await _mockService.Object.CadastrarCursoAsync(dto);

            Assert.Equal(expectedGuid, result);
            _mockService.Verify(s => s.CadastrarCursoAsync(dto), Times.Once);
        }

        [Fact]
        public async Task AtualizarCursoAsync_Deve_Ser_Chamado()
        {
            var cursoId = Guid.NewGuid();
            var dto = new AtualizaCursoViewModel
            {
                Id = cursoId,
                Titulo = "Curso Atualiza",
                Descricao = "Descrição Atualiza",
                ativo = false,
                Preco = 200m
            };

            _mockService.Setup(s => s.AtualizarCursoAsync(cursoId, dto)).Returns(Task.CompletedTask);

            await _mockService.Object.AtualizarCursoAsync(cursoId, dto);

            _mockService.Verify(s => s.AtualizarCursoAsync(cursoId, dto), Times.Once);
        }

        [Fact]
        public async Task DesativarCursoAsync_Deve_RetornarCursoDto()
        {
            var cursoId = Guid.NewGuid();
            var dto = new CursoDto
            {
                Id = cursoId,
                Titulo = "Curso",
                Ativo = false,
                Preco = 120m,
                CargaHoraria = 10,
                QuantidadeAulas = 2,
                DataCriacao = DateTime.UtcNow
            };

            _mockService.Setup(s => s.DesativarCursoAsync(cursoId)).ReturnsAsync(dto);

            var result = await _mockService.Object.DesativarCursoAsync(cursoId);

            Assert.False(result.Ativo);
            Assert.Equal(dto.Id, result.Id);
            _mockService.Verify(s => s.DesativarCursoAsync(cursoId), Times.Once);
        }

        [Fact]
        public async Task AtivarCursoAsync_Deve_RetornarCursoDto()
        {
            var cursoId = Guid.NewGuid();
            var dto = new CursoDto
            {
                Id = cursoId,
                Titulo = "Curso",
                Ativo = true,
                Preco = 120m,
                CargaHoraria = 10,
                QuantidadeAulas = 2,
                DataCriacao = DateTime.UtcNow
            };

            _mockService.Setup(s => s.AtivarCursoAsync(cursoId)).ReturnsAsync(dto);

            var result = await _mockService.Object.AtivarCursoAsync(cursoId);

            Assert.True(result.Ativo);
            Assert.Equal(dto.Id, result.Id);
            _mockService.Verify(s => s.AtivarCursoAsync(cursoId), Times.Once);
        }

        [Fact]
        public async Task ObterPorIdAsync_Deve_RetornarCursoDto()
        {
            var cursoId = Guid.NewGuid();
            var dto = new CursoDto
            {
                Id = cursoId,
                Titulo = "Curso",
                Ativo = true,
                Preco = 100m,
                CargaHoraria = 20,
                QuantidadeAulas = 5,
                DataCriacao = DateTime.UtcNow
            };

            _mockService.Setup(s => s.ObterPorIdAsync(cursoId)).ReturnsAsync(dto);

            var result = await _mockService.Object.ObterPorIdAsync(cursoId);

            Assert.Equal(dto.Id, result.Id);
            Assert.Equal(dto.Titulo, result.Titulo);
            _mockService.Verify(s => s.ObterPorIdAsync(cursoId), Times.Once);
        }

        [Fact]
        public async Task ObterTodosAsync_Deve_RetornarLista()
        {
            var lista = new List<CursoDto>
            {
                new CursoDto { Id = Guid.NewGuid(), Titulo = "Curso 1", Ativo = true, Preco = 100m },
                new CursoDto { Id = Guid.NewGuid(), Titulo = "Curso 2", Ativo = false, Preco = 200m }
            };

            _mockService.Setup(s => s.ObterTodosAsync()).ReturnsAsync(lista);

            var result = await _mockService.Object.ObterTodosAsync();

            Assert.Equal(2, ((List<CursoDto>)result).Count);
            _mockService.Verify(s => s.ObterTodosAsync(), Times.Once);
        }

        [Fact]
        public async Task ObterAtivosAsync_Deve_RetornarListaDeCursosAtivos()
        {
            var lista = new List<CursoDto>
            {
                new CursoDto { Id = Guid.NewGuid(), Titulo = "Curso 1", Ativo = true, Preco = 100m },
                new CursoDto { Id = Guid.NewGuid(), Titulo = "Curso 2", Ativo = true, Preco = 200m }
            };

            _mockService.Setup(s => s.ObterAtivosAsync()).ReturnsAsync(lista);

            var result = await _mockService.Object.ObterAtivosAsync();

            Assert.All(result, c => Assert.True(c.Ativo));
            _mockService.Verify(s => s.ObterAtivosAsync(), Times.Once);
        }
    }
}
