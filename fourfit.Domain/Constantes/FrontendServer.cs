using System.Text.Json;

namespace fourfit.Domain.Constantes
{
    public static class FrontendServer
    {
        private sealed class FrontendSettings
        {
            public string? PublicWebBaseUrl { get; set; }
        }

        private static readonly Lazy<FrontendSettings> Settings = new(LoadSettings);

        public static string PUBLIC_WEB_BASE_URL => Settings.Value.PublicWebBaseUrl ?? "https://fourfit.com.br";

        private static FrontendSettings LoadSettings()
        {
            var environmentName =
                Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ??
                Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ??
                "Production";

            var baseSettings = ReadSettingsFile("appsettings.json");
            var environmentSettings = ReadSettingsFile($"appsettings.{environmentName}.json");

            return new FrontendSettings
            {
                PublicWebBaseUrl = FirstNonEmpty(
                    Environment.GetEnvironmentVariable("FOURFIT_PUBLIC_WEB_BASE_URL"),
                    environmentSettings.PublicWebBaseUrl,
                    baseSettings.PublicWebBaseUrl,
                    "https://fourfit.com.br"),
            };
        }

        private static FrontendSettings ReadSettingsFile(string fileName)
        {
            foreach (var filePath in BuildCandidatePaths(fileName))
            {
                var settings = TryReadSettingsFile(filePath);

                if (settings is not null)
                {
                    return settings;
                }
            }

            return new FrontendSettings();
        }

        private static IEnumerable<string> BuildCandidatePaths(string fileName)
        {
            yield return Path.Combine(Directory.GetCurrentDirectory(), fileName);
            yield return Path.Combine(AppContext.BaseDirectory, fileName);
        }

        private static FrontendSettings? TryReadSettingsFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return null;
                }

                using var document = JsonDocument.Parse(File.ReadAllText(filePath));

                if (!document.RootElement.TryGetProperty("Frontend", out var frontendSection))
                {
                    return null;
                }

                return new FrontendSettings
                {
                    PublicWebBaseUrl =
                        frontendSection.TryGetProperty("PublicWebBaseUrl", out var property) && property.ValueKind == JsonValueKind.String
                            ? property.GetString()
                            : null,
                };
            }
            catch
            {
                return null;
            }
        }

        private static string FirstNonEmpty(params string?[] values)
        {
            return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
        }
    }
}
