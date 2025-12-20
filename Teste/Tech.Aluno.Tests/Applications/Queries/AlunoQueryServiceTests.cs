
using AutoMapper;
using Moq;
using System.Reflection;
using Tech.Aluno.Application.Queries;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.SharedDTO.Aluno;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Tests.Applications.Queries
{
    public class AlunoQueryServiceTests
    {
        private readonly Mock<IAlunoRepository> _alunoRepositoryMock;
        private readonly Mock<ICursoRepository> _cursoRepositoryMock;
        private readonly Mock<IMatriculaRepository> _matriculaRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly AlunoQueryService _service;

        public AlunoQueryServiceTests()
        {
            _alunoRepositoryMock = new Mock<IAlunoRepository>();
            _cursoRepositoryMock = new Mock<ICursoRepository>();
            _matriculaRepositoryMock = new Mock<IMatriculaRepository>();
            _mapperMock = new Mock<IMapper>();

            _service = new AlunoQueryService(
                _alunoRepositoryMock.Object,
                _matriculaRepositoryMock.Object,
                _cursoRepositoryMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public async Task EvolucaoCursoPorMatriculaAsync_DeveRetornarNull_QuandoMatriculaNaoEncontrada()
        {
            Guid matriculaId = Guid.NewGuid();

            _matriculaRepositoryMock
                .Setup(m => m.ObterPorIdAsync(matriculaId))
                .ReturnsAsync((Matricula)null);

            var result = await _service.EvolucaoCursoPorMatriculaAsync(matriculaId);

            Assert.Null(result);
            _matriculaRepositoryMock.Verify(m => m.ObterPorIdAsync(matriculaId), Times.Once);
        }

        [Fact]
        public async Task Deve_CalcularCorretamente_Quando_ExistiremAulas()
        {
            var matriculaId = Guid.NewGuid();
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();

            var matricula = new Matricula(cursoId, alunoId, DateTime.Now, StatusMatricula.PagamentoRealizado)
            {
                Id = matriculaId
            };

            var curso = new Curso("Titulo Teste qui e um teste", "Descrição Teste qui e um teste", true, DateTime.Now, 100m)
            {
                Id = cursoId
            };

            var aulasField = typeof(Curso).GetField("_aulas", BindingFlags.NonPublic | BindingFlags.Instance);
            aulasField.SetValue(curso, new List<Aula>
        {
            new Aula { Id = Guid.NewGuid() },
            new Aula { Id = Guid.NewGuid() },
            new Aula { Id = Guid.NewGuid() },
            new Aula { Id = Guid.NewGuid() }
        });

            var aulasAssistidas = new List<AulaAssistida>
        {
            new AulaAssistida(matriculaId, Guid.NewGuid(), DateTime.Now),
            new AulaAssistida(matriculaId, Guid.NewGuid(), DateTime.Now)
        };

            var dto = new MatriculaDto();

            _matriculaRepositoryMock.Setup(x => x.ObterPorIdAsync(matriculaId)).ReturnsAsync(matricula);
            _cursoRepositoryMock.Setup(x => x.ObterPorIdAsync(cursoId)).ReturnsAsync(curso);
            _alunoRepositoryMock.Setup(x => x.AulasAssistidasPorMatricula(matriculaId)).ReturnsAsync(aulasAssistidas);

            _mapperMock.Setup(x => x.Map<MatriculaDto>(matricula)).Returns(dto);

            var result = await _service.EvolucaoCursoPorMatriculaAsync(matriculaId);

            Assert.NotNull(result);
            Assert.Equal(4, result.TotalAulas);
            Assert.Equal(2, result.AulasAssistidas);
            Assert.Equal(2, result.AulasFaltantes);
            Assert.Equal(50.00m, result.Porcentagem);
        }

        [Fact]
        public async Task Deve_RetornarZero_Quando_CursoNaoTiverAulas()
        {
            var matriculaId = Guid.NewGuid();
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();

            var matricula = new Matricula(cursoId, alunoId, DateTime.Now, StatusMatricula.PagamentoRealizado)
            {
                Id = matriculaId
            };

            var curso = new Curso("Teste qui e um teste", "Desc qui e um teste", true, DateTime.Now, 50m)
            {
                Id = cursoId
            };

            // Curso sem aulas
            var aulasField = typeof(Curso).GetField("_aulas", BindingFlags.NonPublic | BindingFlags.Instance);
            aulasField.SetValue(curso, new List<Aula>());

            var dto = new MatriculaDto();

            _matriculaRepositoryMock.Setup(x => x.ObterPorIdAsync(matriculaId)).ReturnsAsync(matricula);
            _cursoRepositoryMock.Setup(x => x.ObterPorIdAsync(cursoId)).ReturnsAsync(curso);
            _alunoRepositoryMock.Setup(x => x.AulasAssistidasPorMatricula(matriculaId)).ReturnsAsync(new List<AulaAssistida>());
            _mapperMock.Setup(x => x.Map<MatriculaDto>(matricula)).Returns(dto);

            var result = await _service.EvolucaoCursoPorMatriculaAsync(matriculaId);

            Assert.Equal(0, result.TotalAulas);
            Assert.Equal(0, result.AulasAssistidas);
            Assert.Equal(0, result.AulasFaltantes);
            Assert.Equal(0, result.Porcentagem);
        }



    }
}
