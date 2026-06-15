using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Contracts
{
    public sealed class PartnerReservationInboundDto
    {
        public PartnerProviderType Provider { get; init; }
        public string ExternalReservationId { get; init; } = string.Empty;
        public string ExternalMemberId { get; init; } = string.Empty;
        public string? ExternalOccurrenceId { get; init; }
        public string? ExternalPlaceId { get; init; }
        public string Status { get; init; } = string.Empty;
        public string? Email { get; init; }
        public string? Document { get; init; }
        public string? ExternalCheckinId { get; init; }
        public string? ValidationToken { get; init; }
        public DateTime OccurrenceDateUtc { get; init; }
        public DateTime ReceivedAtUtc { get; init; } = DateTime.UtcNow;
    }
}
