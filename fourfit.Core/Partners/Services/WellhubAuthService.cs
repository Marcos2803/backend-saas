using System.Net.Http.Headers;
using System.Text.Json;
using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Caching.Memory;

namespace fourfit.Core.Partners.Services
{
    public sealed class WellhubAuthService : IWellhubAuthService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _memoryCache;

        public WellhubAuthService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IMemoryCache memoryCache)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _memoryCache = memoryCache;
        }

        public async Task<PartnerAuthTokenDto> AuthenticateAsync(PartnerIntegrationConfig config)
        {
            if (config.Provider != Domain.Enumerables.PartnerProviderType.Wellhub)
            {
                throw new InvalidOperationException(
                    "A autenticacao Wellhub so pode ser usada com configuracoes do provider Wellhub.");
            }

            if (string.IsNullOrWhiteSpace(config.ClientId) ||
                string.IsNullOrWhiteSpace(config.ClientSecret))
            {
                throw new InvalidOperationException(
                    "ClientId e ClientSecret sao obrigatorios para autenticar no Wellhub.");
            }

            var cacheKey = BuildCacheKey(config);
            if (_memoryCache.TryGetValue(cacheKey, out PartnerAuthTokenDto? cachedToken) &&
                cachedToken != null &&
                cachedToken.ExpiresAtUtc > DateTime.UtcNow.AddMinutes(2))
            {
                return cachedToken;
            }

            var baseUrl = WellhubConfigurationResolver.ResolveBaseUrl(_configuration, config.Environment);
            var authPath = WellhubConfigurationResolver.ResolveAuthPath(_configuration);

            using var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(baseUrl.TrimEnd('/'));
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            using var request = new HttpRequestMessage(HttpMethod.Post, authPath)
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["client_id"] = config.ClientId.Trim(),
                    ["client_secret"] = config.ClientSecret.Trim()
                })
            };

            using var response = await client.SendAsync(request);
            var payload = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Falha ao autenticar no Wellhub: {(int)response.StatusCode} {payload}");
            }

            using var document = JsonDocument.Parse(payload);
            var root = document.RootElement;

            var accessToken =
                TryReadString(root, "access_token") ??
                throw new InvalidOperationException(
                    "A autenticacao do Wellhub nao retornou access_token.");

            var expiresInSeconds =
                TryReadInt(root, "expires_in") ??
                TryReadInt(root, "expiresIn") ??
                3600;

            var token = new PartnerAuthTokenDto
            {
                AccessToken = accessToken,
                ExpiresAtUtc = DateTime.UtcNow.AddSeconds(expiresInSeconds),
                TokenType = TryReadString(root, "token_type") ?? "Bearer"
            };

            var cacheUntilUtc =
                token.ExpiresAtUtc > DateTime.UtcNow.AddMinutes(1)
                    ? token.ExpiresAtUtc.AddMinutes(-1)
                    : token.ExpiresAtUtc;

            _memoryCache.Set(
                cacheKey,
                token,
                new DateTimeOffset(cacheUntilUtc));

            return token;
        }

        private static string BuildCacheKey(PartnerIntegrationConfig config)
        {
            return $"partners:wellhub:token:{config.Id}:{(int)config.Environment}:{config.ClientId?.Trim()}";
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

            if (value.ValueKind == JsonValueKind.String &&
                int.TryParse(value.GetString(), out var parsedNumber))
            {
                return parsedNumber;
            }

            return null;
        }
    }
}
