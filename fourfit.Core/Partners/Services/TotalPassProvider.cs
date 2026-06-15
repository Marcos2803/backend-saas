using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using Microsoft.Extensions.Configuration;

namespace fourfit.Core.Partners.Services
{
    public sealed class TotalPassProvider : IPartnerProvider
    {
        private const string DefaultBaseUrl = "https://api.totalpass.com";
        private const string DefaultCreateEventPath = "/partner/events";
        private const string DefaultCreateOccurrencePath = "/partner/event-occurrence";
        private const string DefaultHideOccurrenceTemplate = "/partner/events/{eventId}/occurrences/{occurrenceId}/visibility";

        private readonly ITotalPassAuthService _partnerAuthService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public TotalPassProvider(
            ITotalPassAuthService partnerAuthService,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _partnerAuthService = partnerAuthService;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public PartnerProviderType ProviderType => PartnerProviderType.TotalPass;

        public async Task<PartnerConnectionTestResultDto> TestConnectionAsync(PartnerIntegrationConfig config)
        {
            var token = await _partnerAuthService.AuthenticateAsync(config);

            return new PartnerConnectionTestResultDto
            {
                Success = !string.IsNullOrWhiteSpace(token.AccessToken),
                Message = "Autenticacao com TotalPass concluida com sucesso."
            };
        }

        public async Task<PartnerClassPublishResultDto> PublishClassAsync(
            PartnerIntegrationConfig config,
            PartnerClassPublishRequestDto request)
        {
            var eventId = await CreateEventAsync(config, request);
            var occurrenceId = await CreateOccurrenceAsync(config, request, eventId);

            return new PartnerClassPublishResultDto
            {
                Provider = ProviderType,
                Success = true,
                ExternalEventId = eventId,
                ExternalOccurrenceId = occurrenceId,
                ExternalStatus = "published",
                Message = "Turma publicada no TotalPass com sucesso."
            };
        }

        public async Task<PartnerClassPublishResultDto> UpdateClassAsync(
            PartnerIntegrationConfig config,
            PartnerClassPublishRequestDto request,
            string externalEventId,
            string? externalOccurrenceId)
        {
            if (string.IsNullOrWhiteSpace(externalEventId))
            {
                throw new InvalidOperationException("ExternalEventId e obrigatorio para atualizar turma no TotalPass.");
            }

            if (string.IsNullOrWhiteSpace(externalOccurrenceId))
            {
                throw new InvalidOperationException("ExternalOccurrenceId e obrigatorio para atualizar turma no TotalPass.");
            }

            await HideClassAsync(config, externalEventId, externalOccurrenceId);
            return await PublishClassAsync(config, request);
        }

        public async Task<PartnerClassPublishResultDto> HideClassAsync(
            PartnerIntegrationConfig config,
            string externalEventId,
            string? externalOccurrenceId)
        {
            if (string.IsNullOrWhiteSpace(externalEventId) || string.IsNullOrWhiteSpace(externalOccurrenceId))
            {
                throw new InvalidOperationException("ExternalEventId e ExternalOccurrenceId sao obrigatorios para ocultar turma.");
            }

            var token = await _partnerAuthService.AuthenticateAsync(config);
            var baseUrl = _configuration["PartnerProviders:TotalPass:BaseUrl"] ?? DefaultBaseUrl;
            var template = _configuration["PartnerProviders:TotalPass:HideOccurrencePathTemplate"] ?? DefaultHideOccurrenceTemplate;
            var path = template
                .Replace("{eventId}", externalEventId.Trim(), StringComparison.Ordinal)
                .Replace("{occurrenceId}", externalOccurrenceId.Trim(), StringComparison.Ordinal);

            using var client = CreateAuthenticatedClient(baseUrl, token);
            using var response = await client.PutAsJsonAsync(path, new { visible = false });
            var payload = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Falha ao ocultar turma no TotalPass: {(int)response.StatusCode} {payload}");
            }

            return new PartnerClassPublishResultDto
            {
                Provider = ProviderType,
                Success = true,
                ExternalEventId = externalEventId,
                ExternalOccurrenceId = externalOccurrenceId,
                ExternalStatus = "hidden",
                Message = "Turma ocultada no TotalPass com sucesso."
            };
        }

        private async Task<string> CreateEventAsync(
            PartnerIntegrationConfig config,
            PartnerClassPublishRequestDto request)
        {
            var token = await _partnerAuthService.AuthenticateAsync(config);
            var baseUrl = _configuration["PartnerProviders:TotalPass:BaseUrl"] ?? DefaultBaseUrl;
            var createEventPath = _configuration["PartnerProviders:TotalPass:CreateEventPath"] ?? DefaultCreateEventPath;

            using var client = CreateAuthenticatedClient(baseUrl, token);
            using var response = await client.PostAsJsonAsync(createEventPath, new
            {
                title = request.Title,
                description = request.Description,
                modality = request.ModalityName,
                instructor = request.CoachName,
                placeId = config.ExternalPlaceId
            });

            var payload = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Falha ao criar evento no TotalPass: {(int)response.StatusCode} {payload}");
            }

            return ExtractIdentifier(payload, "id", "eventId");
        }

        private async Task<string> CreateOccurrenceAsync(
            PartnerIntegrationConfig config,
            PartnerClassPublishRequestDto request,
            string eventId)
        {
            var token = await _partnerAuthService.AuthenticateAsync(config);
            var baseUrl = _configuration["PartnerProviders:TotalPass:BaseUrl"] ?? DefaultBaseUrl;
            var createOccurrencePath = _configuration["PartnerProviders:TotalPass:CreateOccurrencePath"] ?? DefaultCreateOccurrencePath;
            var startDate = request.DataAula.Date.Add(request.HoraInicio);
            var endDate = request.DataAula.Date.Add(request.HoraFim);

            using var client = CreateAuthenticatedClient(baseUrl, token);
            using var response = await client.PostAsJsonAsync(createOccurrencePath, new
            {
                eventId,
                placeId = config.ExternalPlaceId,
                startsAt = startDate.ToString("O"),
                endsAt = endDate.ToString("O"),
                capacity = request.CapacidadeMaxima,
                hasSlotConfirmation = config.HasSlotConfirmation,
                waitingListEnabled = request.PermiteListaEspera
            });

            var payload = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Falha ao criar ocorrencia no TotalPass: {(int)response.StatusCode} {payload}");
            }

            return ExtractIdentifier(payload, "id", "occurrenceId");
        }

        private HttpClient CreateAuthenticatedClient(string baseUrl, PartnerAuthTokenDto token)
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(baseUrl.TrimEnd('/'));
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(token.TokenType, token.AccessToken);
            return client;
        }

        private static string ExtractIdentifier(string payload, params string[] propertyNames)
        {
            using var document = JsonDocument.Parse(payload);
            var root = document.RootElement;

            foreach (var propertyName in propertyNames)
            {
                if (root.TryGetProperty(propertyName, out var property) &&
                    property.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(property.GetString()))
                {
                    return property.GetString()!;
                }
            }

            throw new InvalidOperationException("A resposta do TotalPass nao retornou o identificador esperado.");
        }
    }
}
