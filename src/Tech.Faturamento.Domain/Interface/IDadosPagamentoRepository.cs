

using Tech.Core.Data;
using Tech.Faturamento.Domain.Entities;

namespace Tech.Faturamento.Domain.Interface
{
    public interface IDadosPagamentoRepository :  IRepository<DadosPagamento>
    {
        Task AdicionarAsync(DadosPagamento dadosPagamento);
    }
}
