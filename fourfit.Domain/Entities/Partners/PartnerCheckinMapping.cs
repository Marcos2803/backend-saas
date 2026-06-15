using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Partners
{
    public class PartnerCheckinMapping
    {
        public long Id { get; set; }
        public PartnerProviderType Provider { get; set; }
        public long CheckinId { get; set; }
        public string? ExternalCheckinId { get; set; }
        public string? ValidationToken { get; set; }
        public string? ExternalStatus { get; set; }
        public DateTime? LastSyncedAt { get; set; }

        public void AtualizarDados(
            string? externalCheckinId,
            string? validationToken,
            string? externalStatus)
        {
            ExternalCheckinId = externalCheckinId?.Trim();
            ValidationToken = validationToken?.Trim();
            ExternalStatus = externalStatus?.Trim();
            LastSyncedAt = DateTime.UtcNow;
        }
    }
}
