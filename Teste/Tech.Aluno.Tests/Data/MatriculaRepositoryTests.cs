using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Data.Context;
using Tech.Aluno.Data.Repositories;
using Tech.Aluno.Domain.Entities;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Tests.Repositories
{
    public class MatriculaRepositoryTests
    {
        private AlunoDbContext CriarContextoInMemory()
        {
            var options = new DbContextOptionsBuilder<AlunoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AlunoDbContext(options);
        }

        private Matricula CriarMatriculaValida()
        {
            return new Matricula(
                Guid.NewGuid(),
                Guid.NewGuid(),
                DateTime.UtcNow,
                StatusMatricula.PendentePagamento
            );
        }

        [Fact]
        public async Task AdicionarAsync_DeveAdicionarMatricula()
        {
            var contexto = CriarContextoInMemory();
            var repo = new MatriculaRepository(contexto);

            var matricula = CriarMatriculaValida();

            await repo.AdicionarAsync(matricula);
            await contexto.SaveChangesAsync();

            var salvo = await contexto.Matriculas.FirstAsync();
            salvo.Should().NotBeNull();
            salvo.Id.Should().Be(matricula.Id);
        }

        [Fact]
        public async Task AtualizarAsync_DeveAtualizarMatricula()
        {
            var contexto = CriarContextoInMemory();
            var repo = new MatriculaRepository(contexto);

            var matricula = CriarMatriculaValida();
            await contexto.Matriculas.AddAsync(matricula);
            await contexto.SaveChangesAsync();

            matricula.statusPagamentoRealizado();

            await repo.AtualizarAsync(matricula);
            await contexto.SaveChangesAsync();

            var atualizado = await contexto.Matriculas.FirstAsync();
            atualizado.Status.Should().Be(StatusMatricula.PagamentoRealizado);
        }

        [Fact]
        public async Task ObterTodosAsync_DeveRetornarTodasMatriculas()
        {
            var contexto = CriarContextoInMemory();
            var repo = new MatriculaRepository(contexto);

            await contexto.Matriculas.AddAsync(CriarMatriculaValida());
            await contexto.Matriculas.AddAsync(CriarMatriculaValida());
            await contexto.SaveChangesAsync();

            var result = await repo.ObterTodosAsync();

            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task ObterPorIdAsync_DeveRetornarMatriculaPorId()
        {
            var contexto = CriarContextoInMemory();
            var repo = new MatriculaRepository(contexto);

            var matricula = CriarMatriculaValida();
            await contexto.Matriculas.AddAsync(matricula);
            await contexto.SaveChangesAsync();

            var encontrado = await repo.ObterPorIdAsync(matricula.Id);

            encontrado.Should().NotBeNull();
            encontrado.Id.Should().Be(matricula.Id);
        }

        [Fact]
        public async Task CheckAlunoJaMatriculado_DeveRetornarTrue_SeMatriculado()
        {
            var contexto = CriarContextoInMemory();
            var repo = new MatriculaRepository(contexto);

            var m = CriarMatriculaValida();
            await contexto.Matriculas.AddAsync(m);
            await contexto.SaveChangesAsync();

            var resultado = await repo.CheckAlunoJaMatriculado(m.AlunoId, m.CursoId);

            resultado.Should().BeTrue();
        }

        [Fact]
        public async Task CheckAlunoJaMatriculado_DeveRetornarFalse_SeNaoMatriculado()
        {
            var contexto = CriarContextoInMemory();
            var repo = new MatriculaRepository(contexto);

            var resultado = await repo.CheckAlunoJaMatriculado(Guid.NewGuid(), Guid.NewGuid());

            resultado.Should().BeFalse();
        }

        [Fact]
        public async Task AdicionarCertificadoAsync_DeveAdicionarCertificado()
        {
            var contexto = CriarContextoInMemory();
            var repo = new MatriculaRepository(contexto);

            var matricula = CriarMatriculaValida();
            await contexto.Matriculas.AddAsync(matricula);
            await contexto.SaveChangesAsync();

            var certificado = new Certificado(matricula.Id);
            certificado.Path();
            certificado.CriarData();

            await repo.AdicionarAsync(certificado);
            await contexto.SaveChangesAsync();

            var salvo = await contexto.Certificados.FirstAsync();

            salvo.Should().NotBeNull();
            salvo.MatriculaId.Should().Be(matricula.Id);
        }

        [Fact]
        public async Task ObterCertificadoPorMatriculaAsync_DeveRetornarCertificado()
        {
            var contexto = CriarContextoInMemory();
            var repo = new MatriculaRepository(contexto);

            var matricula = CriarMatriculaValida();
            await contexto.Matriculas.AddAsync(matricula);

            var certificado = new Certificado(matricula.Id);
            certificado.CriarData();
            certificado.Path();

            await contexto.Certificados.AddAsync(certificado);
            await contexto.SaveChangesAsync();

            var encontrado = await repo.ObterCertificadoPorMatriculaAsync(matricula.Id);

            encontrado.Should().NotBeNull();
            encontrado.MatriculaId.Should().Be(matricula.Id);
        }


    }
}
