using AutoMapper;
using Tech.Conteudo.Application.AutoMapper;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Domain.Entities;

namespace Tech.Conteudo.Tests.Applications.AutoMapper
{
    public class ViewModelToDomainMappingProfileTests
    {
        private readonly IMapper _mapper;

        public ViewModelToDomainMappingProfileTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ViewModelToDomainMappingProfile>();
            });

            config.AssertConfigurationIsValid(); 
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Deve_Mapear_CursoViewModel_Para_Curso()
        {
            // Arrange
            var viewModel = new CursoViewModel
            {
                Titulo = "Curso Teste",
                Descricao = "Descrição do curso teste",
                ativo = true,
                Preco = 100
            };

            // Act
            var curso = _mapper.Map<Curso>(viewModel);

            // Assert
            Assert.Equal(viewModel.Titulo, curso.Titulo);
            Assert.Equal(viewModel.Descricao, curso.Descricao);
            Assert.Equal(viewModel.ativo, curso.Ativo);
            Assert.Equal(viewModel.Preco, curso.Preco);
        }

        [Fact]
        public void Deve_Mapear_AtualizaCursoViewModel_Para_Curso()
        {
            // Arrange
            var viewModel = new AtualizaCursoViewModel
            {
                Id = Guid.NewGuid(),
                Titulo = "Curso Atualizado",
                Descricao = "Descrição atualizada",
                ativo = false,
                Preco = 200
            };

            // Act
            var curso = _mapper.Map<Curso>(viewModel);

            // Assert
            Assert.Equal(viewModel.Titulo, curso.Titulo);
            Assert.Equal(viewModel.Descricao, curso.Descricao);
            Assert.Equal(viewModel.ativo, curso.Ativo);
            Assert.Equal(viewModel.Preco, curso.Preco);
        }

        [Fact]
        public void Deve_Mapear_AulaViewModel_Para_Aula()
        {
            // Arrange
            var viewModel = new AulaViewModel
            {
                cursoId = Guid.NewGuid(),
                Descricao = "Aula Teste",
                TempoDeAula = 60,
                OrdemAula = 1,
                url = "http://teste.com"
            };

            // Act
            var aula = _mapper.Map<Aula>(viewModel);

            // Assert
            Assert.Equal(viewModel.cursoId, aula.CursoId);
            Assert.Equal(viewModel.Descricao, aula.Descricao);
            Assert.Equal(viewModel.TempoDeAula, aula.TempoDeAula);
            Assert.Equal(viewModel.OrdemAula, aula.OrdemAula);
            Assert.Equal(viewModel.url, aula.Url);
        }

        [Fact]
        public void Deve_Mapear_AtualizaAulaViewModel_Para_Aula()
        {
            // Arrange
            var viewModel = new AtualizaAulaViewModel
            {
                Id = Guid.NewGuid(),
                cursoId = Guid.NewGuid(),
                Descricao = "Aula Atualizada",
                TempoDeAula = 45,
                OrdemAula = 2,
                url = "http://atualizado.com"
            };

            // Act
            var aula = _mapper.Map<Aula>(viewModel);

            // Assert
            Assert.Equal(viewModel.cursoId, aula.CursoId);
            Assert.Equal(viewModel.Descricao, aula.Descricao);
            Assert.Equal(viewModel.TempoDeAula, aula.TempoDeAula);
            Assert.Equal(viewModel.OrdemAula, aula.OrdemAula);
            Assert.Equal(viewModel.url, aula.Url);
        }
    }
}
