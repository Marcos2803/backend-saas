using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Partners
{
    public class PartnerReservationMapping
    {
        public long Id { get; set; }
        public PartnerProviderType Provider { get; set; }
        public long ReservaAulaId { get; set; }
        public string? ExternalReservationId { get; set; }
        public string? ExternalMemberId { get; set; }
        public string? ExternalStatus { get; set; }
        public DateTime? LastSyncedAt { get; set; }

        public void AtualizarSync(
            string? externalReservationId,
            string? externalMemberId,
            string? externalStatus)
        {
            ExternalReservationId = externalReservationId?.Trim();
            ExternalMemberId = externalMemberId?.Trim();
            ExternalStatus = externalStatus?.Trim();
            LastSyncedAt = DateTime.UtcNow;
        }
    }
}
