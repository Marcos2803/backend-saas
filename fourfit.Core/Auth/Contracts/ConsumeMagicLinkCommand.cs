namespace fourfit.Core.Auth.Contracts
{
    public sealed class ConsumeMagicLinkCommand
    {
        public string Token { get; init; } = string.Empty;
        public bool IssueCookie { get; init; } = true;
    }
}
