namespace fourfit.Core.Partners.Contracts
{
    public sealed class PartnerConnectionTestResultDto
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
        public DateTime TestedAtUtc { get; init; } = DateTime.UtcNow;
    }
}
