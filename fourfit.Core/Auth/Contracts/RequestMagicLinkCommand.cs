namespace fourfit.Core.Auth.Contracts
{
    public sealed class RequestMagicLinkCommand
    {
        public string Email { get; init; } = string.Empty;
        public long? VisitanteId { get; init; }
        public string Purpose { get; init; } = "VisitorAccess";
        public string? RedirectPath { get; init; }
    }
}
