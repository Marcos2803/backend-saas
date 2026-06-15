namespace fourfit.Core.Auth.Contracts
{
    public sealed class CanonicalSessionEnvelopeDto
    {
        public bool IsAuthenticated { get; init; }
        public SessionResponseDto Session { get; init; } = new();
    }
}
