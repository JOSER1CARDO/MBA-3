using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.SharedDTO.Aluno.Enum;
using Tech.Faturamento.Data.Context;
using Tech.Faturamento.Data.Repositories;
using Tech.Faturamento.Domain.Entities;

namespace Tech.Faturamento.Tests.Data.Repositories
{
    public class PagamentoRepositoryTests : IDisposable
    {
        private readonly FaturamentoDbContext _context;
        private readonly PagamentoRepository _repository;

        public PagamentoRepositoryTests()
        {
            // Configurar InMemoryDb
            var options = new DbContextOptionsBuilder<FaturamentoDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new FaturamentoDbContext(options);
            _repository = new PagamentoRepository(_context);
        }

        public void Dispose()
        {
            _repository.Dispose();
            _context.Dispose();
        }

        [Fact]
        public void UnitOfWork_DeveRetornarContext()
        {
            var uow = _repository.UnitOfWork;
            Assert.NotNull(uow);
            Assert.Equal(_context, uow);
        }

        [Fact]
        public async Task AdicionarAsync_DeveAdicionarPagamento()
        {
            // Arrange
            var pagamento = new DadosPagamento(
                matriculaId: Guid.NewGuid(),
                statusPagamento: StatusPagamento.Pendente,
                dataPagamento: DateTime.Now,
                valor: 150,
                numero: "123456789012",
                nomeTitular: "João Silva",
                validade: "12/25",
                cVV: "123"
            );

            // Act
            await _repository.AdicionarAsync(pagamento);
            await _context.SaveChangesAsync(); 

            // Assert
            var dbPagamento = await _context.Pagamento.FirstOrDefaultAsync(p => p.Id == pagamento.Id);
            Assert.NotNull(dbPagamento);
            Assert.Equal(pagamento.Valor, dbPagamento.Valor);
            Assert.Equal(pagamento.Numero, dbPagamento.Numero);
            Assert.Equal(pagamento.NomeTitular, dbPagamento.NomeTitular);
            Assert.Equal(pagamento.Validade, dbPagamento.Validade);
            Assert.Equal(pagamento.CVV, dbPagamento.CVV);
        }

        [Fact]
        public void Dispose_NaoDeveLancarExcecao()
        {
            var repo = new PagamentoRepository(_context);
            var ex = Record.Exception(() => repo.Dispose());
            Assert.Null(ex);
        }
    }
}
