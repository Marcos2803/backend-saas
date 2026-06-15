namespace fourfit.Core.Partners.Contracts
{
    public sealed class PartnerAuthTokenDto
    {
        public string AccessToken { get; init; } = string.Empty;
        public DateTime ExpiresAtUtc { get; init; }
        public string TokenType { get; init; } = "Bearer";
    }
}
