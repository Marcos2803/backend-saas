using fourfit.Core.Financeiro.Contracts;

namespace fourfit.Core.Financeiro
{
    public interface IFinanceiroAdministrativoReadService
    {
        Task<FinanceiroDashboardDto> ObterDashboardAsync(long estabelecimentoId, DateTime referencia);
        Task<IReadOnlyCollection<FinanceiroContaReceberDto>> ObterContasReceberAsync(long estabelecimentoId, DateTime inicio, DateTime fim);
        Task<FinanceiroInadimplenciaResumoDto> ObterInadimplenciaAsync(long estabelecimentoId, DateTime referencia);
        Task<IReadOnlyCollection<FinanceiroMovimentoCaixaDto>> ObterMovimentosCaixaAsync(long estabelecimentoId, DateTime inicio, DateTime fim);
        Task<FinanceiroContaReceberConciliacaoDetalheDto?> ObterConciliacaoContaReceberAsync(long contaReceberId);
    }
}
