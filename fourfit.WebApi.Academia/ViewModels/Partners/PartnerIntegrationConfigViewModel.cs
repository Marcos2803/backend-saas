using fourfit.Domain.Enumerables;

namespace fourfit.WebApi.Academia.ViewModels.Partners
{
    public class PartnerIntegrationConfigViewModel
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
        public bool HasPartnerApiKey { get; set; }
        public bool HasPlaceApiKey { get; set; }
        public bool HasClientSecret { get; set; }
        public bool HasWebhookSecret { get; set; }
    }
}
