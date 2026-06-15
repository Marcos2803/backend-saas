using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Contracts
{
    public sealed class PartnerWebhookEnvelopeDto
    {
        public PartnerProviderType Provider { get; init; }
        public string EventType { get; init; } = string.Empty;
        public string? ExternalEventId { get; init; }
        public string? IdempotencyKey { get; init; }
        public string Payload { get; init; } = string.Empty;
        public IReadOnlyDictionary<string, string> Headers { get; init; } =
            new Dictionary<string, string>();
    }
}
