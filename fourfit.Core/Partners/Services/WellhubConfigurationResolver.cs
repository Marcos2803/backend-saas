using fourfit.Domain.Enumerables;
using Microsoft.Extensions.Configuration;

namespace fourfit.Core.Partners.Services
{
    internal static class WellhubConfigurationResolver
    {
        private const string DefaultSandboxBaseUrl = "https://pilot-api.clients.wellhub.com";
        private const string DefaultProductionBaseUrl = "https://api.clients.wellhub.com";
        private const string DefaultAuthPath = "/oauth/token";
        private const string DefaultEligibilityPathTemplate = "/eligibility/v2/employees/{identifier}";

        public static string ResolveBaseUrl(
            IConfiguration configuration,
            PartnerEnvironmentType environment)
        {
            return environment switch
            {
                PartnerEnvironmentType.Sandbox =>
                    configuration["PartnerProviders:Wellhub:Environments:Sandbox:BaseUrl"] ??
                    DefaultSandboxBaseUrl,
                PartnerEnvironmentType.Production =>
                    configuration["PartnerProviders:Wellhub:Environments:Production:BaseUrl"] ??
                    DefaultProductionBaseUrl,
                _ => throw new InvalidOperationException(
                    "A configuracao do Wellhub requer um ambiente valido (Sandbox ou Production).")
            };
        }

        public static string ResolveAuthPath(IConfiguration configuration)
        {
            return configuration["PartnerProviders:Wellhub:AuthPath"] ?? DefaultAuthPath;
        }

        public static string ResolveEligibilityLookupPath(
            IConfiguration configuration,
            string identifier)
        {
            var template =
                configuration["PartnerProviders:Wellhub:EligibilityLookupPathTemplate"] ??
                DefaultEligibilityPathTemplate;

            return template.Replace(
                "{identifier}",
                Uri.EscapeDataString(identifier.Trim()),
                StringComparison.Ordinal);
        }
    }
}
