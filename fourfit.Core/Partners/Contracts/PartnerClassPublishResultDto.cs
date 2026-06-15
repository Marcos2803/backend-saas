using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Contracts
{
    public sealed class PartnerClassPublishResultDto
    {
        public PartnerProviderType Provider { get; init; }
        public bool Success { get; init; }
        public string? ExternalEventId { get; init; }
        public string? ExternalOccurrenceId { get; init; }
        public string? ExternalStatus { get; init; }
        public string Message { get; init; } = string.Empty;
        public DateTime SyncedAtUtc { get; init; } = DateTime.UtcNow;
    }
}
