using System.Text.Json;

namespace fourfit.Domain.Constantes
{
    public class EmailServer
    {
        private sealed class EmailSettings
        {
            public string? SmtpHost { get; set; }
            public int? SmtpPort { get; set; }
            public string? FromEmail { get; set; }
            public string? FromPass { get; set; }
            public string? FromName { get; set; }
        }

        private static readonly Lazy<EmailSettings> Settings = new(LoadSettings);

        public static string SMTP_HOST => Settings.Value.SmtpHost ?? "smtp.gmail.com";
        public static int SMTP_PORT => Settings.Value.SmtpPort ?? 587;
        public static string FROM_EMAIL => Settings.Value.FromEmail ?? string.Empty;
        public static string FROM_PASS => Settings.Value.FromPass ?? string.Empty;
        public static string FROM_NAME => Settings.Value.FromName ?? "FourFit";

        private static EmailSettings LoadSettings()
        {
            var environmentName =
                Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ??
                Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ??
                "Production";

            var baseSettings = ReadSettingsFile("appsettings.json");
            var environmentSettings = ReadSettingsFile($"appsettings.{environmentName}.json");

            return new EmailSettings
            {
                SmtpHost = FirstNonEmpty(
                    Environment.GetEnvironmentVariable("FOURFIT_SMTP_HOST"),
                    environmentSettings.SmtpHost,
                    baseSettings.SmtpHost,
                    "smtp.gmail.com"),
                SmtpPort =
                    TryParsePort(Environment.GetEnvironmentVariable("FOURFIT_SMTP_PORT")) ??
                    environmentSettings.SmtpPort ??
                    baseSettings.SmtpPort ??
                    587,
                FromEmail = FirstNonEmpty(
                    Environment.GetEnvironmentVariable("FOURFIT_SMTP_EMAIL"),
                    environmentSettings.FromEmail,
                    baseSettings.FromEmail,
                    string.Empty),
                FromPass = FirstNonEmpty(
                    Environment.GetEnvironmentVariable("FOURFIT_SMTP_PASSWORD"),
                    environmentSettings.FromPass,
                    baseSettings.FromPass,
                    string.Empty),
                FromName = FirstNonEmpty(
                    Environment.GetEnvironmentVariable("FOURFIT_SMTP_FROM_NAME"),
                    environmentSettings.FromName,
                    baseSettings.FromName,
                    "FourFit"),
            };
        }

        private static EmailSettings ReadSettingsFile(string fileName)
        {
            foreach (var filePath in BuildCandidatePaths(fileName))
            {
                var settings = TryReadSettingsFile(filePath);

                if (settings is not null)
                {
                    return settings;
                }
            }

            return new EmailSettings();
        }

        private static IEnumerable<string> BuildCandidatePaths(string fileName)
        {
            yield return Path.Combine(Directory.GetCurrentDirectory(), fileName);
            yield return Path.Combine(AppContext.BaseDirectory, fileName);
        }

        private static EmailSettings? TryReadSettingsFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return null;
                }

                using var document = JsonDocument.Parse(File.ReadAllText(filePath));

                if (!document.RootElement.TryGetProperty("Email", out var emailSection))
                {
                    return null;
                }

                return new EmailSettings
                {
                    SmtpHost = ReadString(emailSection, "SmtpHost"),
                    SmtpPort = ReadInt(emailSection, "SmtpPort"),
                    FromEmail = ReadString(emailSection, "FromEmail"),
                    FromPass = ReadString(emailSection, "FromPass"),
                    FromName = ReadString(emailSection, "FromName"),
                };
            }
            catch
            {
                return null;
            }
        }

        private static string? ReadString(JsonElement section, string propertyName)
        {
            return section.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
                ? property.GetString()
                : null;
        }

        private static int? ReadInt(JsonElement section, string propertyName)
        {
            return section.TryGetProperty(propertyName, out var property) && property.TryGetInt32(out var value)
                ? value
                : null;
        }

        private static int? TryParsePort(string? value)
        {
            return int.TryParse(value, out var port) ? port : null;
        }

        private static string FirstNonEmpty(params string?[] values)
        {
            return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
        }
    }
}
