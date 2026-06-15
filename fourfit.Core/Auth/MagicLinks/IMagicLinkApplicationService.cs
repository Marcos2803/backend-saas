using fourfit.Core.Auth.Contracts;

namespace fourfit.Core.Auth.MagicLinks
{
    public interface IMagicLinkApplicationService
    {
        Task RequestAsync(
            RequestMagicLinkCommand command,
            string? ip,
            string? userAgent,
            CancellationToken cancellationToken = default);

        Task<SignInResultDto> ConsumeAsync(
            ConsumeMagicLinkCommand command,
            string? ip,
            CancellationToken cancellationToken = default);
    }
}
