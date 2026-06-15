using fourfit.Core.Partners.Contracts;

namespace fourfit.Core.Partners
{
    public interface IPartnerWebhookProcessor
    {
        Task ProcessAsync(PartnerWebhookEnvelopeDto envelope);
        Task ReprocessAsync(long webhookLogId);
    }
}
