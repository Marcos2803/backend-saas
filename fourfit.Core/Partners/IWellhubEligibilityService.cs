using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;

namespace fourfit.Core.Partners
{
    public interface IWellhubEligibilityService
    {
        Task<WellhubEligibilityLookupResultDto> LookupAsync(
            PartnerIntegrationConfig config,
            string identifier,
            CancellationToken cancellationToken = default);
    }
}
