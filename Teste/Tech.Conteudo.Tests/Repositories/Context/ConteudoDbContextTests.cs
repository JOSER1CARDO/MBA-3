using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Data.Context;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.Messages;

namespace Tech.Conteudo.Tests.Repositories.Context
{
    public class ConteudoDbContextTests
    {
        private ConteudoDbContext CreateContext(string name)
        {
            var options = new DbContextOptionsBuilder<ConteudoDbContext>()
                .UseInMemoryDatabase(name)
                .Options;

            return new ConteudoDbContext(options);
        }

        [Fact]
        public async Task Commit_DeveRetornarTrue_QuandoInserirCurso()
        {
            // Arrange
            var context = CreateContext(nameof(Commit_DeveRetornarTrue_QuandoInserirCurso));

            var curso = new Curso(
                titulo: "Curso de Teste",
                descricao: "Descrição teste",
                ativo: true,
                dataCriacao: DateTime.UtcNow,
                preco: 99.90m
            );

            context.Cursos.Add(curso);

            // Act
            var resultado = await context.Commit();

            // Assert
            Assert.True(resultado);
        }

        [Fact]
        public async Task Commit_DeveRetornarFalse_QuandoNadaForModificado()
        {
            var context = CreateContext(nameof(Commit_DeveRetornarFalse_QuandoNadaForModificado));

            var resultado = await context.Commit();

            Assert.False(resultado);
        }

        [Fact]
        public async Task DeveInserirERecuperarCurso()
        {
            var context = CreateContext(nameof(DeveInserirERecuperarCurso));

            var curso = new Curso(
                titulo: "Curso .NET",
                descricao: "Completo",
                ativo: true,
                dataCriacao: DateTime.UtcNow,
                preco: 150m
            );

            context.Cursos.Add(curso);
            await context.Commit();

            var dbCurso = await context.Cursos.FirstAsync();

            Assert.NotNull(dbCurso);
            Assert.Equal("Curso .NET", dbCurso.Titulo);
            Assert.Equal("Completo", dbCurso.Descricao);
        }

        [Fact]
        public async Task DeveInserirAulaRelacionadaAoCurso()
        {
            var context = CreateContext(nameof(DeveInserirAulaRelacionadaAoCurso));

            var curso = new Curso(
                titulo: "Curso de C#",
                descricao: "C# Essencial",
                ativo: true,
                dataCriacao: DateTime.UtcNow,
                preco: 200m
            );

            context.Cursos.Add(curso);
            await context.Commit();

            var aula = new Aula(
                cursoId: curso.Id,
                descricao: "Introdução",
                tempoDeAula: 10,
                ordemAula: 1,
                url: "https://video.com/aula1"
            );

            context.Aulas.Add(aula);
            await context.Commit();

            var aulaDb = await context.Aulas.FirstAsync();

            Assert.NotNull(aulaDb);
            Assert.Equal(curso.Id, aulaDb.CursoId);
            Assert.Equal("Introdução", aulaDb.Descricao);
        }

        [Fact]
        public void OnModelCreating_DeveIgnorarEvent()
        {
            // Arrange
            var context = CreateContext("ModelCreatingTest");

            // Act
            var model = context.Model;

            // Assert
            Assert.Null(model.FindEntityType(typeof(Event)));
        }
    }
}
