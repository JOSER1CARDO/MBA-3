using Tech.Core.Data;
using Tech.Faturamento.Data.Context;
using Tech.Faturamento.Domain.Entities;
using Tech.Faturamento.Domain.Interface;

namespace Tech.Faturamento.Data.Repositories
{
    public class PagamentoRepository : IDadosPagamentoRepository
    {
        private readonly FaturamentoDbContext _context;

        public PagamentoRepository(FaturamentoDbContext context)
        {
            _context = context;
        }
        public IUnitOfWork UnitOfWork => _context;

        public async Task AdicionarAsync(DadosPagamento dadosPagamento)
        {
            await _context.Pagamento.AddAsync(dadosPagamento);
        }


        public void Dispose()
        {
            _context?.Dispose();
            GC.SuppressFinalize(this);
        }

    }
}
