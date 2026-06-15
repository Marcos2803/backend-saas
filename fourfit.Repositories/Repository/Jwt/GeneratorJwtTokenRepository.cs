using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Jwt;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace fourfit.Repositories.Repository.Jwt
{
    public class GeneratorJwtTokenRepository : IGenerateJwtTokenrRepository
    {
        private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(1);

        private readonly IConfiguration _config;

        public GeneratorJwtTokenRepository(IConfiguration config)
        {
            _config = config;
        }

        public Task<string> CreateTokenAsync(
            Usuarios user,
            IEnumerable<Claim> userClaims,
            IEnumerable<string> roles,
            IEnumerable<int> empresaIds,
            IEnumerable<int> estabelecimentoIds,
            int? activeEmpresaId,
            int? activeEstabelecimentoId,
            string? activeProfile,
            int? activeCargoId,
            string? activeCargoNome,
            IEnumerable<string> scopes,
            string operationalAssignmentsPayload,
            CancellationToken cancellationToken = default)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var normalizedRoles = roles?
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray() ?? Array.Empty<string>();

            var fullName = string.Join(" ",
                new[] { user.PrimeiroNome, user.UltimoNome }
                    .Where(value => !string.IsNullOrWhiteSpace(value)))
                .Trim();

            var email = user.Email?.Trim();
            var userName = user.UserName?.Trim();

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, userName ?? email ?? user.Id),
                new("ff_user_id", user.Id),
                new("ff_email", email ?? string.Empty),
                new("ff_empresa_ids", string.Join(",", empresaIds.Distinct())),
                new("ff_estabelecimento_ids", string.Join(",", estabelecimentoIds.Distinct())),
                new("ff_active_empresa_id", activeEmpresaId?.ToString() ?? string.Empty),
                new("ff_active_estabelecimento_id", activeEstabelecimentoId?.ToString() ?? string.Empty),
                new("ff_active_profile", activeProfile ?? string.Empty),
                new("ff_active_cargo_id", activeCargoId?.ToString() ?? string.Empty),
                new("ff_active_cargo_nome", activeCargoNome ?? string.Empty),
                new("ff_scopes", string.Join(",", (scopes ?? Array.Empty<string>())
                    .Where(scope => !string.IsNullOrWhiteSpace(scope))
                    .Distinct(StringComparer.OrdinalIgnoreCase))),
                new("ff_operational_assignments", operationalAssignmentsPayload ?? "[]")
            };

            if (!string.IsNullOrWhiteSpace(email))
            {
                claims.Add(new Claim(ClaimTypes.Email, email));
            }

            if (!string.IsNullOrWhiteSpace(fullName))
            {
                claims.Add(new Claim("FullName", fullName));
            }

            if (userClaims != null)
            {
                claims.AddRange(userClaims);
            }

            foreach (var role in normalizedRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            if (key.KeySize <= 0)
                throw new InvalidOperationException("Chave de segurança inválida ou não configurada.");

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.Add(TokenLifetime),
                signingCredentials: credentials);

            return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}
