using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Data.Context;
using Tech.Aluno.Domain.Entities;
using Tech.Core.Messages;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Tests.Data.Context
{
    public class AlunoDbContextTests
    {
        private AlunoDbContext CriarContexto(string nomeDb)
        {
            var options = new DbContextOptionsBuilder<AlunoDbContext>()
                .UseInMemoryDatabase(nomeDb)
                .Options;

            return new AlunoDbContext(options);
        }

        private Domain.Entities.Aluno CriarAlunoValido()
        {
            return new Domain.Entities.Aluno(
                id: Guid.NewGuid(),
                nome: "João Silva",
                email: "joao@email.com",
                ativo: true,
                adm: false,
                dataCriacao: new DateTime(2024, 1, 1)
            );
        }

        private Matricula CriarMatriculaValida(Guid alunoId)
        {
            return new Matricula(
                cursoId: Guid.NewGuid(),
                alunoId: alunoId,
                dataMatricula: new DateTime(2024, 2, 1),
                status: StatusMatricula.PagamentoRealizado
            );
        }

        private Certificado CriarCertificadoValido(Guid matriculaId)
        {
            return new Certificado(matriculaId);
        }

        private AulaAssistida CriarAulaAssistidaValida(Guid matriculaCursoId)
        {
            return new AulaAssistida(
                matriculaCursoId: matriculaCursoId,
                aulaId: Guid.NewGuid(),
                dataTermino: new DateTime(2024, 3, 1)
            );
        }

        [Fact]
        public async Task Commit_DeveRetornarTrue_QuandoHaAlteracoes()
        {
            var ctx = CriarContexto(nameof(Commit_DeveRetornarTrue_QuandoHaAlteracoes));

            var aluno = CriarAlunoValido();
            ctx.Alunos.Add(aluno);

            var resultado = await ctx.Commit();

            Assert.True(resultado);
        }

        [Fact]
        public async Task Commit_DeveRetornarFalse_QuandoNaoHaAlteracoes()
        {
            var ctx = CriarContexto(nameof(Commit_DeveRetornarFalse_QuandoNaoHaAlteracoes));

            var resultado = await ctx.Commit();

            Assert.False(resultado);
        }

        [Fact]
        public async Task DbSet_Alunos_DeveInserirELerCorretamente()
        {
            var ctx = CriarContexto(nameof(DbSet_Alunos_DeveInserirELerCorretamente));

            var aluno = CriarAlunoValido();
            ctx.Alunos.Add(aluno);
            await ctx.Commit();

            var salvo = await ctx.Alunos.FirstOrDefaultAsync();

            Assert.NotNull(salvo);
            Assert.Equal("João Silva", salvo.Nome);
            Assert.Equal("joao@email.com", salvo.Email);
        }

        [Fact]
        public async Task DbSet_Matriculas_DeveInserirELerCorretamente()
        {
            var ctx = CriarContexto(nameof(DbSet_Matriculas_DeveInserirELerCorretamente));

            var aluno = CriarAlunoValido();
            ctx.Alunos.Add(aluno);
            await ctx.Commit();

            var matricula = CriarMatriculaValida(aluno.Id);
            ctx.Matriculas.Add(matricula);
            await ctx.Commit();

            var salva = await ctx.Matriculas.FirstOrDefaultAsync();

            Assert.NotNull(salva);
            Assert.Equal(aluno.Id, salva.AlunoId);
            Assert.Equal(StatusMatricula.PagamentoRealizado, salva.Status);
        }

        [Fact]
        public async Task DbSet_Certificados_DeveInserirELerCorretamente()
        {
            var ctx = CriarContexto(nameof(DbSet_Certificados_DeveInserirELerCorretamente));

            var aluno = CriarAlunoValido();
            ctx.Alunos.Add(aluno);
            await ctx.Commit();

            var matricula = CriarMatriculaValida(aluno.Id);
            ctx.Matriculas.Add(matricula);
            await ctx.Commit();

            var certificado = CriarCertificadoValido(matricula.Id);
            ctx.Certificados.Add(certificado);
            await ctx.Commit();

            var salvo = await ctx.Certificados.FirstOrDefaultAsync();

            Assert.NotNull(salvo);
            Assert.Equal(matricula.Id, salvo.MatriculaId);
        }

        [Fact]
        public async Task DbSet_AulaAssistidas_DeveInserirELerCorretamente()
        {
            var ctx = CriarContexto(nameof(DbSet_AulaAssistidas_DeveInserirELerCorretamente));

            var aluno = CriarAlunoValido();
            ctx.Alunos.Add(aluno);
            await ctx.Commit();

            var matricula = CriarMatriculaValida(aluno.Id);
            ctx.Matriculas.Add(matricula);
            await ctx.Commit();

            var aulaAssistida = CriarAulaAssistidaValida(matricula.Id);
            ctx.AulaAssistidas.Add(aulaAssistida);
            await ctx.Commit();

            var salva = await ctx.AulaAssistidas.FirstOrDefaultAsync();

            Assert.NotNull(salva);
            Assert.Equal(matricula.Id, salva.MatriculaCursoId);
        }


        [Fact]
        public void OnModelCreating_DeveIgnorarEvent()
        {
            var ctx = CriarContexto(nameof(OnModelCreating_DeveIgnorarEvent));

            var model = ctx.Model.FindEntityType(typeof(Event));

            Assert.Null(model);
        }

        [Fact]
        public void OnModelCreating_DeveAplicarConfiguracoesDoAssembly()
        {
            var ctx = CriarContexto(nameof(OnModelCreating_DeveAplicarConfiguracoesDoAssembly));

            var entidadeAluno = ctx.Model.FindEntityType(typeof(Domain.Entities.Aluno));

            Assert.NotNull(entidadeAluno);
            Assert.NotEmpty(entidadeAluno.GetProperties());
        }




    }
}
