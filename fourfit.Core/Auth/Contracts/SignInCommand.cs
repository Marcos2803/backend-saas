namespace fourfit.Core.Auth.Contracts
{
    public sealed class SignInCommand
    {
        public string UserName { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public bool IssueCookie { get; init; } = true;
    }
}
