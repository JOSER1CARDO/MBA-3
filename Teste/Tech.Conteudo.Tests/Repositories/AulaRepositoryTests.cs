using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Data.Context;
using Tech.Conteudo.Data.Repositories;
using Tech.Conteudo.Domain.Entities;

namespace Tech.Conteudo.Tests.Repositories
{
    public class AulaRepositoryTests
    {
        private static ConteudoDbContext CriarContextoInMemory(string dbName)
        {
            var options = new DbContextOptionsBuilder<ConteudoDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            return new ConteudoDbContext(options);
        }

        private Aula CriarAulaValida()
        {
            return new Aula(
                Guid.NewGuid(),
                "Descrição válida",
                2,
                1,
                "https://urlvalida.com/aula"
            );
        }

        [Fact]
        public async Task AdicionarAsync_deve_adicionar_aula_no_contexto()
        {
            var context = CriarContextoInMemory("AdicionarAula");
            var repo = new AulaRepository(context);

            var aula = CriarAulaValida();

            await repo.AdicionarAsync(aula);
            await context.SaveChangesAsync();

            var aulaDb = await context.Aulas.FindAsync(aula.Id);

            aulaDb.Should().NotBeNull();
            aulaDb.Descricao.Should().Be(aula.Descricao);
        }

        [Fact]
        public async Task AtualizarAsync_deve_atualizar_aula()
        {
            var context = CriarContextoInMemory("AtualizarAula");
            var repo = new AulaRepository(context);

            var aula = CriarAulaValida();
            await repo.AdicionarAsync(aula);
            await context.SaveChangesAsync();

            // alterar descrição
            aula.AlterarDecricaoAula("Nova descrição válida");

            await repo.AtualizarAsync(aula);
            await context.SaveChangesAsync();

            var aulaDb = await context.Aulas.FindAsync(aula.Id);

            aulaDb.Descricao.Should().Be("Nova descrição válida");
        }

        [Fact]
        public async Task ObterPorIdAsync_deve_retornar_aula_quando_existente()
        {
            var context = CriarContextoInMemory("ObterPorId");
            var repo = new AulaRepository(context);

            var aula = CriarAulaValida();

            await repo.AdicionarAsync(aula);
            await context.SaveChangesAsync();

            var aulaDb = await repo.ObterPorIdAsync(aula.Id);

            aulaDb.Should().NotBeNull();
            aulaDb.Id.Should().Be(aula.Id);
        }

        [Fact]
        public async Task ObterPorIdAsync_deve_retornar_null_quando_nao_existente()
        {
            var context = CriarContextoInMemory("ObterPorIdNull");
            var repo = new AulaRepository(context);

            var aulaDb = await repo.ObterPorIdAsync(Guid.NewGuid());

            aulaDb.Should().BeNull();
        }

        [Fact]
        public async Task ObterTodosAsync_deve_retornar_todas_as_aulas()
        {
            var context = CriarContextoInMemory("ObterTodos");
            var repo = new AulaRepository(context);

            var aula1 = CriarAulaValida();
            var aula2 = CriarAulaValida();

            await repo.AdicionarAsync(aula1);
            await repo.AdicionarAsync(aula2);
            await context.SaveChangesAsync();

            var aulas = await repo.ObterTodosAsync();

            aulas.Should().HaveCount(2);
        }

        [Fact]
        public void UnitOfWork_deve_retornar_o_contexto()
        {
            var context = CriarContextoInMemory("UnitOfWork");
            var repo = new AulaRepository(context);

            repo.UnitOfWork.Should().Be(context);
        }

        [Fact]
        public void Dispose_deve_dispor_o_contexto_sem_excecao()
        {
            var context = CriarContextoInMemory("DisposeDb");
            var repo = new AulaRepository(context);

            Action act = () => repo.Dispose();

            act.Should().NotThrow();
        }


    }
}
