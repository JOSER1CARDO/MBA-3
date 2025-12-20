

using AutoMapper;
using Moq;
using Tech.Aluno.Application.Services;
using Tech.Aluno.Application.ViewModel;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Aluno;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Tests.Applications
{
    public class MatriculaAppServiceTests
    {
        private readonly Mock<IMatriculaRepository> _matriculaRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly MatriculaAppService _service;

        public MatriculaAppServiceTests()
        {
            _matriculaRepositoryMock = new Mock<IMatriculaRepository>();
            _mapperMock = new Mock<IMapper>();

            _service = new MatriculaAppService(
                _matriculaRepositoryMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public async Task CadastrarMatriculaAsync_DeveCadastrarComSucesso()
        {
            var dto = new MatriculaViewModel
            {
                AlunoId = Guid.NewGuid(),
                CursoId = Guid.NewGuid()
            };

            var matricula = new Matricula(dto.CursoId, dto.AlunoId, DateTime.Now, StatusMatricula.PendentePagamento);

            _mapperMock
                .Setup(m => m.Map<Matricula>(dto))
                .Returns(matricula);

            _matriculaRepositoryMock
                .Setup(r => r.UnitOfWork.Commit())
                .ReturnsAsync(true);
            var retorno = await _service.CadastrarMatriculaAsync(dto);

            Assert.NotEqual(Guid.Empty, retorno);

            _matriculaRepositoryMock.Verify(r => r.AdicionarAsync(matricula), Times.Once);
            _matriculaRepositoryMock.Verify(r => r.UnitOfWork.Commit(), Times.Once);

            Assert.Equal(StatusMatricula.PendentePagamento, matricula.Status);
            Assert.True(matricula.DataMatricula != default);
        }

        [Fact]
        public async Task ObterPorIdAsync_DeveRetornarMatricula()
        {
            var id = Guid.NewGuid();
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, StatusMatricula.PagamentoRealizado);

            var dto = new MatriculaDto
            {
                Id = id,
                AlunoId = matricula.AlunoId,
                CursoId = matricula.CursoId
            };

            _matriculaRepositoryMock
                .Setup(r => r.ObterPorIdAsync(id))
                .ReturnsAsync(matricula);

            _mapperMock
                .Setup(m => m.Map<MatriculaDto>(matricula))
                .Returns(dto);

            var resultado = await _service.ObterPorIdAsync(id);

            Assert.NotNull(resultado);
            Assert.Equal(dto.Id, resultado.Id);

            _matriculaRepositoryMock.Verify(r => r.ObterPorIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task ObterPorIdAsync_DeveLancarException_QuandoNaoEncontrado()
        {
            var id = Guid.NewGuid();

            _matriculaRepositoryMock
                .Setup(r => r.ObterPorIdAsync(id))
                .ReturnsAsync((Matricula?)null);

            var ex = await Assert.ThrowsAsync<DomainException>(() =>
                _service.ObterPorIdAsync(id)
            );

            Assert.Equal("matricula não encontrado", ex.Message);
        }


    }
}
