using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;

namespace fourfit.Core.Partners
{
    public interface IWellhubAuthService
    {
        Task<PartnerAuthTokenDto> AuthenticateAsync(PartnerIntegrationConfig config);
    }
}
