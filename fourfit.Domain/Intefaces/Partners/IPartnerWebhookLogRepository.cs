using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Intefaces.Partners
{
    public interface IPartnerWebhookLogRepository
    {
        Task<IEnumerable<PartnerWebhookLog>> BuscarTodosAsync(
            PartnerProviderType? provider = null,
            long? configId = null,
            int? estabelecimentoId = null,
            bool? processed = null,
            int take = 50);
        Task<PartnerWebhookLog?> BuscarPorIdAsync(long id);
        Task<PartnerWebhookLog?> BuscarPorIdempotencyKeyAsync(string idempotencyKey, PartnerProviderType provider);
        Task Cadastrar(PartnerWebhookLog entity);
        Task Atualizar(PartnerWebhookLog entity);
    }
}
