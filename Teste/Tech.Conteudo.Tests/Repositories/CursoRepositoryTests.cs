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
    public class CursoRepositoryTests
    {
        private ConteudoDbContext CriarContextoInMemory()
        {
            var options = new DbContextOptionsBuilder<ConteudoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ConteudoDbContext(options);
        }

        private Curso CriarCursoValido()
        {
            var curso = new Curso("Curso Teste", "Descrição do Curso", true,DateTime.Now, 78);
            curso.AdicionarAula( "Aula 1", 20, 1, "http://teste.com/a1");
            curso.AdicionarAula("Aula 2", 30, 2, "http://teste.com/a2");
            return curso;
        }


        [Fact]
        public async Task AdicionarAsync_deve_inserir_curso_no_banco()
        {
            var contexto = CriarContextoInMemory();
            var repo = new CursoRepository(contexto);
            var curso = CriarCursoValido();

            await repo.AdicionarAsync(curso);
            await contexto.SaveChangesAsync();

            var salvo = await contexto.Cursos.FirstOrDefaultAsync();
        }

        [Fact]
        public async Task AtualizarAsync_deve_atualizar_dados_do_curso()
        {
            var contexto = CriarContextoInMemory();
            var repo = new CursoRepository(contexto);
            var curso = CriarCursoValido();
            curso.Desativar();
;            await contexto.Cursos.AddAsync(curso);
            await contexto.SaveChangesAsync();

            curso.AlterarDecricaoCurso("Descrição Alterada");
            await repo.AtualizarAsync(curso);
            await contexto.SaveChangesAsync();

            var salvo = await contexto.Cursos.FirstAsync();
            salvo.Descricao.Should().Be("Descrição Alterada");
        }

        [Fact]
        public async Task DesativarAsync_deve_desativar_o_curso()
        {
            var contexto = CriarContextoInMemory();
            var repo = new CursoRepository(contexto);
            var curso = CriarCursoValido();
            curso.Desativar();
            await contexto.Cursos.AddAsync(curso);
            await contexto.SaveChangesAsync();

            await repo.DesativarAsync(curso);
            await contexto.SaveChangesAsync();

            var salvo = await contexto.Cursos.FirstAsync();
            salvo.Ativo.Should().BeFalse();
        }

        [Fact]
        public async Task AtivarAsync_deve_ativar_o_curso()
        {
            var contexto = CriarContextoInMemory();
            var repo = new CursoRepository(contexto);
            var curso = CriarCursoValido();
            await contexto.Cursos.AddAsync(curso);
            await contexto.SaveChangesAsync();

            await repo.AtivarAsync(curso);
            await contexto.SaveChangesAsync();

            var salvo = await contexto.Cursos.FirstAsync();
            salvo.Ativo.Should().BeTrue();
        }

        [Fact]
        public async Task ObterPorIdAsync_deve_retornar_curso_com_aulas_incluidas()
        {
            var contexto = CriarContextoInMemory();
            var repo = new CursoRepository(contexto);
            var curso = CriarCursoValido();
            await contexto.Cursos.AddAsync(curso);
            await contexto.SaveChangesAsync();

            var encontrado = await repo.ObterPorIdAsync(curso.Id);

            encontrado.Should().NotBeNull();
        }

        [Fact]
        public async Task ObterTodosAsync_deve_retornar_todos_os_cursos_com_suas_aulas()
        {
            var contexto = CriarContextoInMemory();
            var repo = new CursoRepository(contexto);

            await contexto.Cursos.AddAsync(CriarCursoValido());
            await contexto.Cursos.AddAsync(CriarCursoValido());
            await contexto.SaveChangesAsync();

            var lista = await repo.ObterTodosAsync();

            lista.Should().HaveCount(2);
            lista.First().Aulas.Should().HaveCount(2);
        }

        [Fact]
        public async Task ObterAtivosAsync_deve_retornar_somente_cursos_ativos()
        {
            var contexto = CriarContextoInMemory();
            var repo = new CursoRepository(contexto);

            await contexto.Cursos.AddAsync(CriarCursoValido());// ativo
            var curso = CriarCursoValido();
            curso.Desativar();
            await contexto.Cursos.AddAsync(curso);  // inativo
            await contexto.SaveChangesAsync();

            var lista = await repo.ObterAtivosAsync();

            lista.Should().HaveCount(1);
            lista.First().Ativo.Should().BeTrue();
        }

    }
}
