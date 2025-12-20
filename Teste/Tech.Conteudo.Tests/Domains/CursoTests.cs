using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.DomainObjects;

namespace Tech.Conteudo.Tests.Domains
{
    public class CursoTests
    {
        private const string TituloValido = "Curso de Testes Automatizados";
        private const string DescricaoValida = "Este é um curso completo sobre testes unitários com xUnit.";
        private const decimal PrecoValido = 149.90m;
        private readonly DateTime DataCriacaoValida = new DateTime(2024, 10, 1);

        private Curso CriarCursoValido()
        {
            return new Curso(
                titulo: TituloValido,
                descricao: DescricaoValida,
                ativo: true,
                dataCriacao: DataCriacaoValida,
                preco: PrecoValido
            );
        }


        #region CRIACAO
        [Fact]
        public void Deve_Criar_Curso_Valido()
        {
            var curso = CriarCursoValido();

            Assert.Equal(TituloValido, curso.Titulo);
            Assert.Equal(DescricaoValida, curso.Descricao);
            Assert.True(curso.Ativo);
            Assert.Equal(DataCriacaoValida, curso.DataCriacao);
            Assert.Equal(PrecoValido, curso.Preco);
        }

        [Theory]
        [InlineData("", DescricaoValida, 100)]
        [InlineData("abc", DescricaoValida, 100)]
        public void Deve_Falhar_Ao_Criar_Curso_Com_Titulo_Invalido(string titulo, string descricao, decimal preco)
        {
            Assert.Throws<DomainException>(() =>
                new Curso(titulo, descricao, true, DateTime.Now, preco)
            );
        }

        [Theory]
        [InlineData("Título válido", "", 100)]
        [InlineData("Título válido", "abc", 100)]
        public void Deve_Falhar_Ao_Criar_Curso_Com_Descricao_Invalida(string titulo, string descricao, decimal preco)
        {
            Assert.Throws<DomainException>(() =>
                new Curso(titulo, descricao, true, DateTime.Now, preco)
            );
        }

        [Fact]
        public void Deve_Falhar_Ao_Criar_Curso_Com_Preco_Invalido()
        {
            Assert.Throws<DomainException>(() =>
                new Curso(TituloValido, DescricaoValida, true, DateTime.Now, -10)
            );
        }


        #endregion


        #region ALTERACAO
        [Fact]
        public void Deve_Alterar_Titulo_Com_Sucesso()
        {
            var curso = CriarCursoValido();

            curso.AlterarTituloCurso("Novo título do curso");

            Assert.Equal("Novo título do curso", curso.Titulo);
        }

        [Fact]
        public void Deve_Falhar_Ao_Alterar_Titulo_Invalido()
        {
            var curso = CriarCursoValido();

            Assert.Throws<DomainException>(() =>
                curso.AlterarTituloCurso("abc")
            );
        }

        [Fact]
        public void Deve_Alterar_Descricao_Com_Sucesso()
        {
            var curso = CriarCursoValido();

            curso.AlterarDecricaoCurso("Descrição alterada com sucesso para testes.");

            Assert.Equal("Descrição alterada com sucesso para testes.", curso.Descricao);
        }

        [Fact]
        public void Deve_Falhar_Ao_Alterar_Descricao_Invalida()
        {
            var curso = CriarCursoValido();

            Assert.Throws<DomainException>(() =>
                curso.AlterarDecricaoCurso("abc")
            );
        }

        [Fact]
        public void Deve_Alterar_Preco_Com_Sucesso()
        {
            var curso = CriarCursoValido();

            curso.AlterarPrecoCurso(299.90m);

            Assert.Equal(299.90m, curso.Preco);
        }

        [Fact]
        public void Deve_Falhar_Ao_Alterar_Preco_Invalido()
        {
            var curso = CriarCursoValido();

            Assert.Throws<DomainException>(() =>
                curso.AlterarPrecoCurso(-5)
            );
        }

        [Fact]
        public void Deve_Desativar_Curso()
        {
            var curso = CriarCursoValido();

            curso.Desativar();

            Assert.False(curso.Ativo);
        }

        [Fact]
        public void Deve_Ativar_Curso()
        {
            var curso = CriarCursoValido();
            curso.Desativar();

            curso.Ativar();

            Assert.True(curso.Ativo);
        }



        #endregion
        [Fact]
        public void ToString_deve_retornar_informacoes_da_curso()
        {
            var curso = CriarCursoValido();
            var resultado = curso.ToString();

            // Assert
            resultado.Contains(DescricaoValida);
            resultado.Contains(TituloValido);
            resultado.Contains(PrecoValido.ToString());
            resultado.Contains(DataCriacaoValida.ToString());
        }



    }
}
