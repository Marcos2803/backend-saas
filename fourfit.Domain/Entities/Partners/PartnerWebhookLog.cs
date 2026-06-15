using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Partners
{
    public class PartnerWebhookLog
    {
        public long Id { get; set; }
        public PartnerProviderType Provider { get; set; }
        public long? ConfigId { get; set; }
        public int? EstabelecimentoId { get; set; }
        public string? EventType { get; set; }
        public string? ExternalEventId { get; set; }
        public string? IdempotencyKey { get; set; }
        public string? Payload { get; set; }
        public bool Processed { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }

        public void VincularContexto(long? configId, int? estabelecimentoId)
        {
            ConfigId = configId;
            EstabelecimentoId = estabelecimentoId;
        }

        public void MarcarProcessado()
        {
            Processed = true;
            ProcessedAt = DateTime.UtcNow;
            ErrorMessage = null;
        }

        public void MarcarFalha(string? errorMessage)
        {
            Processed = false;
            ProcessedAt = DateTime.UtcNow;
            ErrorMessage = errorMessage?.Trim();
        }
    }
}
