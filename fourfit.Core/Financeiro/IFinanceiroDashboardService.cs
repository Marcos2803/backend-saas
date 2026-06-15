using fourfit.Core.Financeiro.Contracts;

namespace fourfit.Core.Financeiro
{
    public interface IFinanceiroDashboardService
    {
        Task<FinanceiroDashboardDto> ObterDashboardAsync(long estabelecimentoId, DateTime referencia);
    }
}
