using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Partners
{
    public class PartnerIntegrationConfig
    {
        public long Id { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public PartnerProviderType Provider { get; set; }
        public PartnerEnvironmentType Environment { get; set; }
        public bool Enabled { get; set; }
        public string? ExternalPlaceId { get; set; }
        public string? PartnerApiKey { get; set; }
        public string? PlaceApiKey { get; set; }
        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }
        public string? WebhookSecret { get; set; }
        public bool HasSlotConfirmation { get; set; }
        public string? Timezone { get; set; }
        public bool SyncClasses { get; set; }
        public bool SyncReservations { get; set; }
        public bool SyncCheckins { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public void AtualizarDados(
            int empresaId,
            int estabelecimentoId,
            PartnerProviderType provider,
            PartnerEnvironmentType environment,
            bool enabled,
            string? externalPlaceId,
            string? partnerApiKey,
            string? placeApiKey,
            string? clientId,
            string? clientSecret,
            string? webhookSecret,
            bool hasSlotConfirmation,
            string? timezone,
            bool syncClasses,
            bool syncReservations,
            bool syncCheckins)
        {
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;
            Provider = provider;
            Environment = environment;
            Enabled = enabled;
            ExternalPlaceId = externalPlaceId?.Trim();
            PartnerApiKey = partnerApiKey?.Trim();
            PlaceApiKey = placeApiKey?.Trim();
            ClientId = clientId?.Trim();
            ClientSecret = clientSecret?.Trim();
            WebhookSecret = webhookSecret?.Trim();
            HasSlotConfirmation = hasSlotConfirmation;
            Timezone = timezone?.Trim();
            SyncClasses = syncClasses;
            SyncReservations = syncReservations;
            SyncCheckins = syncCheckins;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
