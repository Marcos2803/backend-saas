using fourfit.Core.Auth.Contracts;

namespace fourfit.Core.Auth.Authentication
{
    public interface IAuthenticationApplicationService
    {
        Task<SignInResultDto> SignInAsync(SignInCommand command, CancellationToken cancellationToken = default);
        Task<string> GenerateTokenAsync(SignInCommand command, CancellationToken cancellationToken = default);
        Task<SignInResultDto> SetActiveContextAsync(string userId, SetActiveContextCommand command, CancellationToken cancellationToken = default);
        Task<SignInResultDto> IssueSessionAsync(string userId, bool issueCookie, CancellationToken cancellationToken = default);
    }
}
