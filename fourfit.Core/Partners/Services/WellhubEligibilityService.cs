using System.Net.Http.Headers;
using System.Text.Json;
using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using Microsoft.Extensions.Configuration;

namespace fourfit.Core.Partners.Services
{
    public sealed class WellhubEligibilityService : IWellhubEligibilityService
    {
        private readonly IWellhubAuthService _wellhubAuthService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public WellhubEligibilityService(
            IWellhubAuthService wellhubAuthService,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _wellhubAuthService = wellhubAuthService;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<WellhubEligibilityLookupResultDto> LookupAsync(
            PartnerIntegrationConfig config,
            string identifier,
            CancellationToken cancellationToken = default)
        {
            var normalizedIdentifier = identifier.Trim();

            if (config.Provider != PartnerProviderType.Wellhub)
            {
                return BuildFailure(
                    config.Environment,
                    normalizedIdentifier,
                    "A consulta de eligibility so pode ser usada com configuracoes Wellhub.");
            }

            if (string.IsNullOrWhiteSpace(normalizedIdentifier))
            {
                return BuildFailure(
                    config.Environment,
                    normalizedIdentifier,
                    "Informe um identificador valido para consultar o eligibility no Wellhub.");
            }

            try
            {
                var token = await _wellhubAuthService.AuthenticateAsync(config);
                var baseUrl = WellhubConfigurationResolver.ResolveBaseUrl(_configuration, config.Environment);
                var path = WellhubConfigurationResolver.ResolveEligibilityLookupPath(
                    _configuration,
                    normalizedIdentifier);

                using var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri(baseUrl.TrimEnd('/'));
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(token.TokenType, token.AccessToken);

                using var response = await client.GetAsync(path, cancellationToken);
                var payload = await response.Content.ReadAsStringAsync(cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    return new WellhubEligibilityLookupResultDto
                    {
                        Success = false,
                        Environment = config.Environment,
                        Identifier = normalizedIdentifier,
                        StatusCode = (int)response.StatusCode,
                        Message =
                            $"Wellhub retornou {(int)response.StatusCode} ao consultar eligibility.",
                        RawPayload = payload
                    };
                }

                return new WellhubEligibilityLookupResultDto
                {
                    Success = true,
                    Environment = config.Environment,
                    Identifier = normalizedIdentifier,
                    Eligible = TryExtractEligible(payload),
                    StatusCode = (int)response.StatusCode,
                    Message = "Consulta de eligibility realizada com sucesso no Wellhub.",
                    RawPayload = payload
                };
            }
            catch (InvalidOperationException ex)
            {
                return BuildFailure(config.Environment, normalizedIdentifier, ex.Message);
            }
            catch (HttpRequestException ex)
            {
                return BuildFailure(
                    config.Environment,
                    normalizedIdentifier,
                    $"Falha de comunicacao com o Wellhub: {ex.Message}");
            }
            catch (JsonException ex)
            {
                return BuildFailure(
                    config.Environment,
                    normalizedIdentifier,
                    $"O Wellhub retornou um payload invalido para eligibility: {ex.Message}");
            }
            catch (Exception ex)
            {
                return BuildFailure(
                    config.Environment,
                    normalizedIdentifier,
                    $"Falha inesperada ao consultar eligibility no Wellhub: {ex.Message}");
            }
        }

        private static WellhubEligibilityLookupResultDto BuildFailure(
            PartnerEnvironmentType environment,
            string identifier,
            string message)
        {
            return new WellhubEligibilityLookupResultDto
            {
                Success = false,
                Environment = environment,
                Identifier = identifier,
                Message = message
            };
        }

        private static bool? TryExtractEligible(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload))
            {
                return null;
            }

            using var document = JsonDocument.Parse(payload);
            return TryExtractEligible(document.RootElement);
        }

        private static bool? TryExtractEligible(JsonElement element)
        {
            if (TryReadBooleanProperty(element, "eligible", out var eligible) ||
                TryReadBooleanProperty(element, "isEligible", out eligible) ||
                TryReadBooleanProperty(element, "is_eligible", out eligible))
            {
                return eligible;
            }

            if (element.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            foreach (var propertyName in new[] { "employee", "member", "eligibility", "data" })
            {
                if (element.TryGetProperty(propertyName, out var nestedElement))
                {
                    var nestedValue = TryExtractEligible(nestedElement);
                    if (nestedValue.HasValue)
                    {
                        return nestedValue;
                    }
                }
            }

            return null;
        }

        private static bool TryReadBooleanProperty(
            JsonElement element,
            string propertyName,
            out bool value)
        {
            value = false;

            if (element.ValueKind != JsonValueKind.Object ||
                !element.TryGetProperty(propertyName, out var property))
            {
                return false;
            }

            if (property.ValueKind == JsonValueKind.True)
            {
                value = true;
                return true;
            }

            if (property.ValueKind == JsonValueKind.False)
            {
                value = false;
                return true;
            }

            if (property.ValueKind == JsonValueKind.String)
            {
                var rawValue = property.GetString();
                if (bool.TryParse(rawValue, out var parsedBoolean))
                {
                    value = parsedBoolean;
                    return true;
                }
            }

            return false;
        }
    }
}
