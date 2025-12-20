using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.ViewModel;

namespace Tech.Conteudo.Tests.Applications.ViewModel
{
    public class CursoViewModelTests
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
            var model = new CursoViewModel();

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Contains(results, r => r.ErrorMessage.Contains("O campo Titulo é obrigatório"));
            Assert.Contains(results, r => r.ErrorMessage.Contains("O campo Descricao é obrigatório"));
            Assert.Equal(2, results.Count);
        }

        [Fact]
        public void Deve_Passar_Quando_Todas_Propriedades_Fornecidas_Corretamente()
        {
            // Arrange
            var model = new CursoViewModel
            {
                Titulo = "Curso de Testes",
                Descricao = "Descrição detalhada do curso",
                ativo = true,
                Preco = 199.99m
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Empty(results);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Deve_Retornar_Erro_Quando_Titulo_Esta_Vazio(string tituloInvalido)
        {
            // Arrange
            var model = new CursoViewModel
            {
                Titulo = tituloInvalido,
                Descricao = "Descrição",
                ativo = true,
                Preco = 100m
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Single(results);
            Assert.Equal("O campo Titulo é obrigatório", results.First().ErrorMessage);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Deve_Retornar_Erro_Quando_Descricao_Esta_Vazio(string descricaoInvalida)
        {
            // Arrange
            var model = new CursoViewModel
            {
                Titulo = "Curso",
                Descricao = descricaoInvalida,
                ativo = false,
                Preco = 50m
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Single(results);
            Assert.Equal("O campo Descricao é obrigatório", results.First().ErrorMessage);
        }

        [Theory]
        [InlineData(-10)]
        [InlineData(-0.01)]
        public void Deve_Retornar_Erro_Quando_Preco_Menor_Que_0(decimal precoInvalido)
        {
            // Arrange
            var model = new CursoViewModel
            {
                Titulo = "Curso",
                Descricao = "Descrição",
                ativo = true,
                Preco = precoInvalido
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Single(results);
            Assert.Contains("O campo Preco precisa ter o valor mínimo de 0", results.First().ErrorMessage);
        }

        [Fact]
        public void Deve_Aceitar_Preco_0()
        {
            // Arrange
            var model = new CursoViewModel
            {
                Titulo = "Curso",
                Descricao = "Descrição",
                ativo = true,
                Preco = 0m
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Empty(results);
        }

        [Fact]
        public void Deve_Aceitar_Preco_Valido_Positive()
        {
            // Arrange
            var model = new CursoViewModel
            {
                Titulo = "Curso",
                Descricao = "Descrição",
                ativo = false,
                Preco = 150.50m
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Empty(results);
        }
    }
}
