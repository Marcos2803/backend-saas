using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Domain.Intefaces.Financeiro
{
    public interface IConfiguracaoFinanceiraEstabelecimentoRepository
    {
        Task<ConfiguracaoFinanceiraEstabelecimento?> BuscarPorEstabelecimentoAsync(long estabelecimentoId);
    }
}
