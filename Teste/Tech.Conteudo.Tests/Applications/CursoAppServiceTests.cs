using AutoMapper;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.Services;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Tests.Applications
{
    public class CursoAppServiceTests
    {
        private readonly Mock<ICursoRepository> _cursoRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CursoAppService _service;

        public CursoAppServiceTests()
        {
            _cursoRepositoryMock = new Mock<ICursoRepository>();
            _mapperMock = new Mock<IMapper>();

            _service = new CursoAppService(_cursoRepositoryMock.Object,_mapperMock.Object);

            _cursoRepositoryMock.Setup(r => r.UnitOfWork.Commit()).ReturnsAsync(true);
        }



        private Curso CriarCursoValido() =>
            new Curso("Curso Teste", "Descrição válida do curso", true, DateTime.UtcNow, 100);



        [Fact]
        public async Task CadastrarCursoAsync_Deve_Mapear_Adicionar_E_Comitar()
        {
            var dto = new CursoViewModel
            {
                Titulo = "Curso Teste",
                Descricao = "Qualquer descrição válida",
                Preco = 200
            };

            var curso = CriarCursoValido();

            _mapperMock.Setup(m => m.Map<Curso>(dto)).Returns(curso);
            var id = await _service.CadastrarCursoAsync(dto);
            id.Should().Be(curso.Id);

            _cursoRepositoryMock.Verify(r => r.AdicionarAsync(curso), Times.Once);
            _cursoRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Once);
        }

        [Fact]
        public async Task AtualizarCursoAsync_Deve_Atualizar_E_Comitar()
        {
            var cursoId = Guid.NewGuid();
            var dto = new AtualizaCursoViewModel
            {
                Titulo = "Novo Título",
                Descricao = "Nova Descrição",
                Preco = 500
            };

            var curso = CriarCursoValido();

            _mapperMock.Setup(m => m.Map<Curso>(dto)).Returns(curso);
            await _service.AtualizarCursoAsync(cursoId, dto);
            _cursoRepositoryMock.Verify(r => r.AtualizarAsync(curso), Times.Once);
            _cursoRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Once);
        }

        [Fact]
        public async Task DesativarCursoAsync_Deve_Desativar_E_Comitar_E_Retornar_DTO()
        {
            var curso = CriarCursoValido();
            var cursoId = curso.Id;

            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(cursoId)).ReturnsAsync(curso);

            var dto = new CursoDto();
            _mapperMock.Setup(m => m.Map<CursoDto>(curso)).Returns(dto);
            var resultado = await _service.DesativarCursoAsync(cursoId);
            curso.Ativo.Should().BeFalse();

            _cursoRepositoryMock.Verify(r => r.AtualizarAsync(curso), Times.Once);
            _cursoRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Once);

            resultado.Should().Be(dto);
        }

        [Fact]
        public async Task DesativarCursoAsync_Deve_Lancar_Excecao_Se_Curso_Nao_Existir()
        {
            var id = Guid.NewGuid();
            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(id)).ReturnsAsync((Curso)null);
            Func<Task> act = async () => await _service.DesativarCursoAsync(id);
            await act.Should().ThrowAsync<DomainException>()
                .WithMessage("Curso não encontrado");
        }

        [Fact]
        public async Task AtivarCursoAsync_Deve_Ativar_E_Comitar_E_Retornar_DTO()
        {
            var curso = CriarCursoValido();
            curso.Desativar();

            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(curso.Id)).ReturnsAsync(curso);

            var dto = new CursoDto();
            _mapperMock.Setup(m => m.Map<CursoDto>(curso)).Returns(dto);
            var resultado = await _service.AtivarCursoAsync(curso.Id);
            curso.Ativo.Should().BeTrue();
            resultado.Should().Be(dto);

            _cursoRepositoryMock.Verify(r => r.AtualizarAsync(curso), Times.Once);
            _cursoRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Once);
        }

        [Fact]
        public async Task AtivarCursoAsync_Deve_Lancar_Excecao_Se_Curso_Nao_Existir()
        {
            var id = Guid.NewGuid();
            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(id)).ReturnsAsync((Curso)null);
            Func<Task> act = async () => await _service.AtivarCursoAsync(id);
            await act.Should().ThrowAsync<DomainException>()
                .WithMessage("Curso não encontrado");
        }

        [Fact]
        public async Task ObterPorIdAsync_Deve_Retornar_DTO()
        {
            var curso = CriarCursoValido();
            var dto = new CursoDto();

            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(curso.Id)).ReturnsAsync(curso);
            _mapperMock.Setup(m => m.Map<CursoDto>(curso)).Returns(dto);
            var resultado = await _service.ObterPorIdAsync(curso.Id);
            resultado.Should().Be(dto);
        }

        [Fact]
        public async Task ObterPorIdAsync_Deve_Lancar_Excecao_Se_Nao_Encontrado()
        {
            var id = Guid.NewGuid();
            _cursoRepositoryMock.Setup(r => r.ObterPorIdAsync(id)).ReturnsAsync((Curso)null);
            Func<Task> act = async () => await _service.ObterPorIdAsync(id);
            await act.Should().ThrowAsync<DomainException>()
                .WithMessage("Curso não encontrado");
        }

        [Fact]
        public async Task ObterAtivosAsync_Deve_Retornar_DTOs()
        {
            var cursos = new List<Curso> { CriarCursoValido() };
            var dtos = new List<CursoDto> { new CursoDto() };

            _cursoRepositoryMock.Setup(r => r.ObterAtivosAsync()).ReturnsAsync(cursos);
            _mapperMock.Setup(m => m.Map<IEnumerable<CursoDto>>(cursos)).Returns(dtos);
            var resultado = await _service.ObterAtivosAsync();
            resultado.Should().BeEquivalentTo(dtos);
        }

        [Fact]
        public async Task ObterTodosAsync_Deve_Retornar_DTOs()
        {
            var cursos = new List<Curso> { CriarCursoValido() };
            var dtos = new List<CursoDto> { new CursoDto() };

            _cursoRepositoryMock.Setup(r => r.ObterTodosAsync()).ReturnsAsync(cursos);
            _mapperMock.Setup(m => m.Map<IEnumerable<CursoDto>>(cursos)).Returns(dtos);
            var resultado = await _service.ObterTodosAsync();
            resultado.Should().BeEquivalentTo(dtos);
        }

    }
}
