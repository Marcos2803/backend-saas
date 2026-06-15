using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Core.Financeiro
{
    public interface IFinanceiroContaReceberService
    {
        Task<ContaReceber> GerarAdesaoAsync(GerarContaReceberAdesaoCommand command);
        Task CancelarAsync(long contaReceberId, string? observacao);
    }
}
