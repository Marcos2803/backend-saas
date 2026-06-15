using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;

namespace fourfit.Core.Partners
{
    public interface IPartnerOperationalDecisionService
    {
        Task<PartnerOperationDecisionResultDto> ProcessTotalPassReservationAsync(
            PartnerIntegrationConfig config,
            Domain.Entities.TurmaAula turma,
            PartnerReservationInboundDto inboundReservation,
            PartnerWebhookLog webhookLog,
            CancellationToken cancellationToken = default);

        Task<PartnerOperationDecisionResultDto> EvaluateWellhubEligibilityAsync(
            PartnerIntegrationConfig config,
            string identifier,
            WellhubEligibilityLookupResultDto? externalLookup = null,
            CancellationToken cancellationToken = default);
    }
}
