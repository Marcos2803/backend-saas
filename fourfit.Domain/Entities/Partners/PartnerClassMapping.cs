using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Partners
{
    public class PartnerClassMapping
    {
        public long Id { get; set; }
        public PartnerProviderType Provider { get; set; }
        public long TurmaAulaId { get; set; }
        public long? GradeHorarioId { get; set; }
        public string? ExternalEventId { get; set; }
        public string? ExternalOccurrenceId { get; set; }
        public string? ExternalStatus { get; set; }
        public PartnerSyncStatus SyncStatus { get; set; }
        public DateTime? LastSyncedAt { get; set; }

        public void AtualizarSync(
            string? externalEventId,
            string? externalOccurrenceId,
            string? externalStatus,
            PartnerSyncStatus syncStatus)
        {
            ExternalEventId = externalEventId?.Trim();
            ExternalOccurrenceId = externalOccurrenceId?.Trim();
            ExternalStatus = externalStatus?.Trim();
            SyncStatus = syncStatus;
            LastSyncedAt = DateTime.UtcNow;
        }
    }
}
