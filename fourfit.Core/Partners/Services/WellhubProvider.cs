using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Services
{
    public sealed class WellhubProvider : IPartnerProvider
    {
        private readonly IWellhubAuthService _wellhubAuthService;

        public WellhubProvider(IWellhubAuthService wellhubAuthService)
        {
            _wellhubAuthService = wellhubAuthService;
        }

        public PartnerProviderType ProviderType => PartnerProviderType.Wellhub;

        public async Task<PartnerConnectionTestResultDto> TestConnectionAsync(PartnerIntegrationConfig config)
        {
            await _wellhubAuthService.AuthenticateAsync(config);

            return new PartnerConnectionTestResultDto
            {
                Success = true,
                Message =
                    $"Autenticacao com Wellhub concluida com sucesso no ambiente {config.Environment}."
            };
        }

        public Task<PartnerClassPublishResultDto> PublishClassAsync(
            PartnerIntegrationConfig config,
            PartnerClassPublishRequestDto request)
        {
            throw new NotSupportedException(
                "O provider Wellhub ainda nao suporta publicacao de turmas nesta fase. Utilize os fluxos de eligibility.");
        }

        public Task<PartnerClassPublishResultDto> UpdateClassAsync(
            PartnerIntegrationConfig config,
            PartnerClassPublishRequestDto request,
            string externalEventId,
            string? externalOccurrenceId)
        {
            throw new NotSupportedException(
                "O provider Wellhub ainda nao suporta atualizacao de turmas nesta fase. Utilize os fluxos de eligibility.");
        }

        public Task<PartnerClassPublishResultDto> HideClassAsync(
            PartnerIntegrationConfig config,
            string externalEventId,
            string? externalOccurrenceId)
        {
            throw new NotSupportedException(
                "O provider Wellhub ainda nao suporta ocultacao de turmas nesta fase. Utilize os fluxos de eligibility.");
        }
    }
}
