using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.ViewModel;

namespace Tech.Conteudo.Tests.Applications.ViewModel
{
    public class AulaViewModelTests
    {
        private IList<ValidationResult> ValidateModel(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void Deve_Retornar_Erros_Quando_PropriedadesObrigatorias_Faltarem()
        {
            // Arrange
            var model = new AulaViewModel();

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Contains(results, r => r.ErrorMessage.Contains("O campo Descricao é obrigatório"));
            Assert.Contains(results, r => r.ErrorMessage.Contains("O campo url é obrigatório"));
            Assert.Equal(2, results.Count);
        }

        [Fact]
        public void Deve_Passar_Quando_Todas_Propriedades_Fornecidas()
        {
            // Arrange
            var model = new AulaViewModel
            {
                cursoId = Guid.NewGuid(),
                Descricao = "Descrição da aula",
                TempoDeAula = 45,
                OrdemAula = 1,
                url = "http://videoaula.com"
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Empty(results); 
        }

        [Fact]
        public void Deve_Retornar_Erro_Quando_Descricao_Esta_Vazia()
        {
            // Arrange
            var model = new AulaViewModel
            {
                cursoId = Guid.NewGuid(),
                Descricao = null,
                TempoDeAula = 30,
                OrdemAula = 1,
                url = "http://videoaula.com"
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Single(results);
            Assert.Equal("O campo Descricao é obrigatório", results.First().ErrorMessage);
        }

        [Fact]
        public void Deve_Retornar_Erro_Quando_Url_Esta_Vazia()
        {
            // Arrange
            var model = new AulaViewModel
            {
                cursoId = Guid.NewGuid(),
                Descricao = "Teste",
                TempoDeAula = 30,
                OrdemAula = 1,
                url = null
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Single(results);
            Assert.Equal("O campo url é obrigatório", results.First().ErrorMessage);
        }

        [Fact]
        public void Deve_Aceitar_Valores_Padrao_Para_TiposValor()
        {
            // Arrange
            var model = new AulaViewModel
            {
                cursoId = Guid.NewGuid(),
                Descricao = "Teste",
                TempoDeAula = 0, 
                OrdemAula = 0,   
                url = "http://video.com"
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Empty(results);
        }
    }
}
