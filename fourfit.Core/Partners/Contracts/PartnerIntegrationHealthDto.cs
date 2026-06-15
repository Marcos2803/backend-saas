using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Contracts
{
    public sealed class PartnerIntegrationHealthDto
    {
        public long ConfigId { get; init; }
        public PartnerProviderType Provider { get; init; }
        public PartnerEnvironmentType Environment { get; init; }
        public int EstabelecimentoId { get; init; }
        public bool Enabled { get; init; }
        public bool SyncClasses { get; init; }
        public bool SyncReservations { get; init; }
        public bool SyncCheckins { get; init; }
        public bool ConnectionOk { get; init; }
        public string Message { get; init; } = string.Empty;
        public int PendingWebhookCount { get; init; }
        public int FailedWebhookCount { get; init; }
        public DateTime? LastWebhookAtUtc { get; init; }
    }
}
