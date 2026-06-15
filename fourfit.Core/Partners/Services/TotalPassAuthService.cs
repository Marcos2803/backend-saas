using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using Microsoft.Extensions.Configuration;

namespace fourfit.Core.Partners.Services
{
    public sealed class TotalPassAuthService : ITotalPassAuthService
    {
        private const string DefaultBaseUrl = "https://api.totalpass.com";
        private const string DefaultAuthPath = "/partner/auth";

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private static readonly Dictionary<long, PartnerAuthTokenDto> TokenCache = new();
        private static readonly object CacheLock = new();

        public TotalPassAuthService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<PartnerAuthTokenDto> AuthenticateAsync(PartnerIntegrationConfig config)
        {
            if (config.Id > 0)
            {
                lock (CacheLock)
                {
                    if (TokenCache.TryGetValue(config.Id, out var cachedToken) &&
                        cachedToken.ExpiresAtUtc > DateTime.UtcNow.AddMinutes(5))
                    {
                        return cachedToken;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(config.PartnerApiKey) ||
                string.IsNullOrWhiteSpace(config.PlaceApiKey))
            {
                throw new InvalidOperationException(
                    "PartnerApiKey e PlaceApiKey sao obrigatorios para autenticar no TotalPass.");
            }

            var baseUrl = _configuration["PartnerProviders:TotalPass:BaseUrl"] ?? DefaultBaseUrl;
            var authPath = _configuration["PartnerProviders:TotalPass:AuthPath"] ?? DefaultAuthPath;

            using var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(baseUrl.TrimEnd('/'));
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await client.PostAsJsonAsync(authPath, new
            {
                partner_api_key = config.PartnerApiKey,
                place_api_key = config.PlaceApiKey
            });

            var payload = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Falha ao autenticar no TotalPass: {(int)response.StatusCode} {payload}");
            }

            using var document = JsonDocument.Parse(payload);
            var root = document.RootElement;

            var accessToken =
                TryReadString(root, "access_token") ??
                TryReadString(root, "token") ??
                throw new InvalidOperationException(
                    "A autenticacao do TotalPass nao retornou access_token.");

            var expiresInSeconds =
                TryReadInt(root, "expires_in") ??
                TryReadInt(root, "expiresIn") ??
                60 * 60 * 24;

            var token = new PartnerAuthTokenDto
            {
                AccessToken = accessToken,
                ExpiresAtUtc = DateTime.UtcNow.AddSeconds(expiresInSeconds),
                TokenType = TryReadString(root, "token_type") ?? "Bearer"
            };

            if (config.Id > 0)
            {
                lock (CacheLock)
                {
                    TokenCache[config.Id] = token;
                }
            }

            return token;
        }

        private static string? TryReadString(JsonElement root, string propertyName)
        {
            return root.TryGetProperty(propertyName, out var value) &&
                   value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
        }

        private static int? TryReadInt(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return null;
            }

            if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number))
            {
                return number;
            }

            return null;
        }
    }
}
