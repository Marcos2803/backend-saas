using fourfit.Core.Financeiro.Contracts;

namespace fourfit.Core.Financeiro.Services
{
    public class FinanceiroDashboardService : IFinanceiroDashboardService
    {
        private readonly IFinanceiroAdministrativoReadService _financeiroAdministrativoReadService;

        public FinanceiroDashboardService(IFinanceiroAdministrativoReadService financeiroAdministrativoReadService)
        {
            _financeiroAdministrativoReadService = financeiroAdministrativoReadService;
        }

        public async Task<FinanceiroDashboardDto> ObterDashboardAsync(long estabelecimentoId, DateTime referencia)
        {
            return await _financeiroAdministrativoReadService.ObterDashboardAsync(estabelecimentoId, referencia);
        }
    }
}
