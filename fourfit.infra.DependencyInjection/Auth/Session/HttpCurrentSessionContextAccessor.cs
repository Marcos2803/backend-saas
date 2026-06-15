using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using fourfit.Domain.Auth.Session;
using Microsoft.AspNetCore.Http;

namespace fourfit.infra.DependencyInjection.Auth.Session
{
    public sealed class HttpCurrentSessionContextAccessor : ICurrentSessionContextAccessor
    {
        private const string FullNameClaimType = "FullName";
        private const string UserIdClaimType = "ff_user_id";
        private const string EmailClaimType = "ff_email";
        private const string EmpresaIdsClaimType = "ff_empresa_ids";
        private const string EstabelecimentoIdsClaimType = "ff_estabelecimento_ids";
        private const string ActiveEmpresaIdClaimType = "ff_active_empresa_id";
        private const string ActiveEstabelecimentoIdClaimType = "ff_active_estabelecimento_id";
        private const string ActiveProfileClaimType = "ff_active_profile";
        private const string ActiveCargoIdClaimType = "ff_active_cargo_id";
        private const string ActiveCargoNomeClaimType = "ff_active_cargo_nome";
        private const string ScopesClaimType = "ff_scopes";
        private const string OperationalAssignmentsClaimType = "ff_operational_assignments";

        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpCurrentSessionContextAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public CurrentSessionContext GetCurrent()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                return new CurrentSessionContext
                {
                    IsAuthenticated = false
                };
            }

            var roles = user.FindAll(ClaimTypes.Role)
                .Select(claim => claim.Value)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var userId = user.FindFirstValue(UserIdClaimType)
                ?? user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);

            var email = user.FindFirstValue(EmailClaimType)
                ?? user.FindFirstValue(ClaimTypes.Email)
                ?? user.FindFirstValue(ClaimTypes.Name);

            var userName = user.FindFirstValue(ClaimTypes.Name)
                ?? user.Identity?.Name
                ?? email;

            return new CurrentSessionContext
            {
                IsAuthenticated = true,
                UserId = userId,
                Email = email,
                UserName = userName,
                FullName = user.FindFirst(FullNameClaimType)?.Value,
                Roles = roles,
                EmpresaIds = ParseIds(user.FindFirstValue(EmpresaIdsClaimType)),
                EstabelecimentoIds = ParseIds(user.FindFirstValue(EstabelecimentoIdsClaimType)),
                ActiveEmpresaId = ParseNullableInt(user.FindFirstValue(ActiveEmpresaIdClaimType)),
                ActiveEstabelecimentoId = ParseNullableInt(user.FindFirstValue(ActiveEstabelecimentoIdClaimType)),
                ActiveProfile = user.FindFirstValue(ActiveProfileClaimType),
                ActiveCargoId = ParseNullableInt(user.FindFirstValue(ActiveCargoIdClaimType)),
                ActiveCargoNome = user.FindFirstValue(ActiveCargoNomeClaimType),
                Scopes = ParseScopes(user.FindFirstValue(ScopesClaimType)),
                OperationalAssignments = ParseOperationalAssignments(user.FindFirstValue(OperationalAssignmentsClaimType))
            };
        }

        private static IReadOnlyCollection<int> ParseIds(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return Array.Empty<int>();

            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(value => int.TryParse(value, out var parsed) ? parsed : (int?)null)
                .Where(value => value.HasValue)
                .Select(value => value!.Value)
                .Distinct()
                .ToArray();
        }

        private static int? ParseNullableInt(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            return int.TryParse(raw, out var parsed) ? parsed : null;
        }

        private static IReadOnlyCollection<string> ParseScopes(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return Array.Empty<string>();

            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        private static IReadOnlyCollection<CurrentOperationalAssignment> ParseOperationalAssignments(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return Array.Empty<CurrentOperationalAssignment>();

            try
            {
                var assignments = JsonSerializer.Deserialize<List<CurrentOperationalAssignmentPayload>>(raw);
                if (assignments == null || assignments.Count == 0)
                    return Array.Empty<CurrentOperationalAssignment>();

                return assignments.Select(assignment => new CurrentOperationalAssignment
                {
                    EmpresaId = assignment.EmpresaId,
                    EstabelecimentoId = assignment.EstabelecimentoId,
                    CargoId = assignment.CargoId,
                    CargoNome = assignment.CargoNome,
                    Scopes = assignment.Scopes?
                        .Where(scope => !string.IsNullOrWhiteSpace(scope))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToArray() ?? Array.Empty<string>(),
                    Source = assignment.Source ?? string.Empty
                }).ToArray();
            }
            catch
            {
                return Array.Empty<CurrentOperationalAssignment>();
            }
        }

        private sealed class CurrentOperationalAssignmentPayload
        {
            public int EmpresaId { get; init; }
            public int EstabelecimentoId { get; init; }
            public int? CargoId { get; init; }
            public string? CargoNome { get; init; }
            public IReadOnlyCollection<string>? Scopes { get; init; }
            public string? Source { get; init; }
        }
    }
}
