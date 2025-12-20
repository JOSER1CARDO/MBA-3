using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.SharedDTO.Aluno.Enum;
using Tech.Faturamento.Data.Context;
using Tech.Faturamento.Domain.Entities;

namespace Tech.Faturamento.Tests.Data.Context
{
    public class FaturamentoDbContextTests : IDisposable
    {
        private readonly FaturamentoDbContext _context;

        public FaturamentoDbContextTests()
        {
            var options = new DbContextOptionsBuilder<FaturamentoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new FaturamentoDbContext(options);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        [Fact]
        public void DbSet_Pagamento_DeveExistir()
        {
            Assert.NotNull(_context.Pagamento);
        }

        [Fact]
        public async Task Commit_DeveRetornarTrue_QuandoHaAlteracoes()
        {
            // Arrange
            var pagamento = new DadosPagamento(
                matriculaId: Guid.NewGuid(),
                statusPagamento: StatusPagamento.Pendente,
                dataPagamento: DateTime.Now,
                valor: 100,
                numero: "123456789012",
                nomeTitular: "João Silva",
                validade: "12/25",
                cVV: "123"
            );

            await _context.Pagamento.AddAsync(pagamento);

            // Act
            var result = await _context.Commit();

            // Assert
            Assert.True(result);

            var dbPagamento = await _context.Pagamento.FirstOrDefaultAsync(p => p.Id == pagamento.Id);
            Assert.NotNull(dbPagamento);
        }

        [Fact]
        public async Task Commit_DeveRetornarFalse_QuandoNaoHaAlteracoes()
        {
            var result = await _context.Commit();
            Assert.False(result);
        }

        [Fact]
        public async Task AdicionarEPegarMultiplosPagamentos()
        {
            // Arrange
            var pagamento1 = new DadosPagamento(Guid.NewGuid(), StatusPagamento.Pendente, DateTime.Now, 100, "123456789012", "João Silva", "12/25", "123");
            var pagamento2 = new DadosPagamento(Guid.NewGuid(), StatusPagamento.Aprovado, DateTime.Now, 200, "987654321098", "Maria Silva", "11/25", "456");

            await _context.Pagamento.AddAsync(pagamento1);
            await _context.Pagamento.AddAsync(pagamento2);

            // Act
            await _context.Commit();
            var pagamentos = await _context.Pagamento.ToListAsync();

            // Assert
            Assert.Equal(2, pagamentos.Count);
            Assert.Contains(pagamentos, p => p.Id == pagamento1.Id);
            Assert.Contains(pagamentos, p => p.Id == pagamento2.Id);
        }
    }
}
