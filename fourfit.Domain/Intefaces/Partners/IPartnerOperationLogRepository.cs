using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Intefaces.Partners
{
    public interface IPartnerOperationLogRepository
    {
        Task<IEnumerable<PartnerOperationLog>> BuscarTodosAsync(
            PartnerProviderType? provider = null,
            long? configId = null,
            int? estabelecimentoId = null,
            PartnerOperationDecisionType? decisionType = null,
            int take = 100);
        Task<PartnerOperationLog?> BuscarPorIdAsync(long id);
        Task<IEnumerable<PartnerOperationLog>> BuscarPorWebhookAsync(long webhookLogId);
        Task Cadastrar(PartnerOperationLog entity);
    }
}
