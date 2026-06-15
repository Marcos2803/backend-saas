using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Intefaces.Partners
{
    public interface IPartnerIntegrationConfigRepository
    {
        Task<IEnumerable<PartnerIntegrationConfig>> BuscarTodosAsync();
        Task<IEnumerable<PartnerIntegrationConfig>> BuscarPorContextoAsync(int empresaId, int estabelecimentoId);
        Task<PartnerIntegrationConfig?> BuscarPorIdAsync(long id);
        Task<PartnerIntegrationConfig?> BuscarPorIdNoContextoAsync(long id, int empresaId, int estabelecimentoId);
        Task<IEnumerable<PartnerIntegrationConfig>> BuscarAtivasParaSincronizacaoAsync(int estabelecimentoId);
        Task<PartnerIntegrationConfig?> BuscarAtivaPorEstabelecimentoAsync(
            int estabelecimentoId,
            PartnerProviderType provider);
        Task<PartnerIntegrationConfig?> BuscarPorEstabelecimentoAsync(
            int estabelecimentoId,
            PartnerProviderType provider);
        Task<PartnerIntegrationConfig?> BuscarAtivaPorExternalPlaceAsync(
            string externalPlaceId,
            PartnerProviderType provider);
        Task Cadastrar(PartnerIntegrationConfig entity);
        Task Atualizar(PartnerIntegrationConfig entity);
    }
}
