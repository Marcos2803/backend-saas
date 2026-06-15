namespace fourfit.Core.Auth.Contracts
{
    public sealed class SignInResultDto
    {
        public string Token { get; init; } = string.Empty;
        public CanonicalSessionEnvelopeDto Response { get; init; } = new();
        public DateTime? ExpiresAtUtc { get; init; }
        public bool ShouldIssueCookie { get; init; }
    }
}
