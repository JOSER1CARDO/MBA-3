
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tech.Aluno.Data.Context;
using Tech.Aluno.Data.Repositories;
using Tech.Aluno.Domain.Entities;

namespace Tech.Aluno.Tests.Repositories
{
    public class AlunoRepositoryTests
    {
        private AlunoDbContext CriarContextoInMemory()
        {
            var options = new DbContextOptionsBuilder<AlunoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AlunoDbContext(options);
        }

        private Domain.Entities.Aluno CriarAlunoValido()
        {
            return new Domain.Entities.Aluno(Guid.NewGuid(),"José Teste","jose@teste.com",true,false,DateTime.Now);
        }
        [Fact]
        public async Task Deve_Adicionar_Aluno()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);
            var aluno = CriarAlunoValido();
            await repo.AdicionarAsync(aluno);
            await contexto.SaveChangesAsync();
            var salvo = await contexto.Alunos.FirstOrDefaultAsync();
            salvo.Should().NotBeNull();
            salvo.Nome.Should().Be(aluno.Nome);
            salvo.Email.Should().Be(aluno.Email);
        }

        [Fact]
        public async Task Deve_Atualizar_Aluno()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);
            var aluno = CriarAlunoValido();

            await repo.AdicionarAsync(aluno);
            await contexto.SaveChangesAsync();
            aluno.AlterarNome("Nome Alterado");
            await repo.AtualizarAsync(aluno);
            await contexto.SaveChangesAsync();
            var salvo = await contexto.Alunos.FirstAsync();
            salvo.Nome.Should().Be("Nome Alterado");
        }

        [Fact]
        public async Task Deve_Verificar_Existencia_De_Email()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);

            var aluno = CriarAlunoValido();
            await repo.AdicionarAsync(aluno);
            await contexto.SaveChangesAsync();
            var existe = await repo.ExisteEmailAsync(aluno.Email);
            existe.Should().BeTrue();
        }

        [Fact]
        public async Task Deve_Obter_Aluno_Por_Id()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);

            var aluno = CriarAlunoValido();
            await repo.AdicionarAsync(aluno);
            await contexto.SaveChangesAsync();
            var encontrado = await repo.ObterPorIdAsync(aluno.Id);
            encontrado.Should().NotBeNull();
            encontrado.Id.Should().Be(aluno.Id);
        }

        [Fact]
        public async Task Deve_Obter_Aluno_Por_Email()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);

            var aluno = CriarAlunoValido();
            await repo.AdicionarAsync(aluno);
            await contexto.SaveChangesAsync();
            var encontrado = await repo.ObterPorEmailAsync(aluno.Email);
            encontrado.Should().NotBeNull();
            encontrado.Email.Should().Be(aluno.Email);
        }

        [Fact]
        public async Task Deve_Desativar_Aluno()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);

            var aluno = CriarAlunoValido();
            await repo.AdicionarAsync(aluno);
            await contexto.SaveChangesAsync();
            await repo.DesativarAsync(aluno);
            await contexto.SaveChangesAsync();
            var salvo = await contexto.Alunos.FirstAsync();
            salvo.Ativo.Should().BeFalse();
        }

        [Fact]
        public async Task Deve_Ativar_Aluno()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);

            var aluno = CriarAlunoValido();
            aluno.Desativar();

            await repo.AdicionarAsync(aluno);
            await contexto.SaveChangesAsync();
            await repo.AtivarAsync(aluno);
            await contexto.SaveChangesAsync();
            var salvo = await contexto.Alunos.FirstAsync();
            salvo.Ativo.Should().BeTrue();
        }

        [Fact]
        public async Task Deve_Adicionar_AulaAssistida()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);

            var aula = new AulaAssistida(Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
            await repo.AdicionarAulaAssistidaAsync(aula);
            await contexto.SaveChangesAsync();
            var salvo = await contexto.AulaAssistidas.FirstOrDefaultAsync();
            salvo.Should().NotBeNull();
            salvo.AulaId.Should().Be(aula.AulaId);
        }

        [Fact]
        public async Task Deve_Listar_AulasAssistidas_Por_Matricula()
        {
            var contexto = CriarContextoInMemory();
            var repo = new AlunoRepository(contexto);

            var matriculaId = Guid.NewGuid();

            var aula1 = new AulaAssistida(matriculaId, Guid.NewGuid(), DateTime.Now);
            var aula2 = new AulaAssistida(matriculaId, Guid.NewGuid(), DateTime.Now);

            await repo.AdicionarAulaAssistidaAsync(aula1);
            await repo.AdicionarAulaAssistidaAsync(aula2);
            await contexto.SaveChangesAsync();
            var lista = await repo.AulasAssistidasPorMatricula(matriculaId);
            lista.Should().HaveCount(2);
            lista.All(a => a.MatriculaCursoId == matriculaId).Should().BeTrue();
        }


    }
}
