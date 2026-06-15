namespace fourfit.Core.Auth.Contracts
{
    public sealed class AuthErrorResponseDto
    {
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
    }
}
