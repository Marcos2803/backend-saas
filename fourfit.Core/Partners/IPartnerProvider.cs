using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners
{
    public interface IPartnerProvider
    {
        PartnerProviderType ProviderType { get; }
        Task<PartnerConnectionTestResultDto> TestConnectionAsync(PartnerIntegrationConfig config);
        Task<PartnerClassPublishResultDto> PublishClassAsync(
            PartnerIntegrationConfig config,
            PartnerClassPublishRequestDto request);
        Task<PartnerClassPublishResultDto> UpdateClassAsync(
            PartnerIntegrationConfig config,
            PartnerClassPublishRequestDto request,
            string externalEventId,
            string? externalOccurrenceId);
        Task<PartnerClassPublishResultDto> HideClassAsync(
            PartnerIntegrationConfig config,
            string externalEventId,
            string? externalOccurrenceId);
    }
}
