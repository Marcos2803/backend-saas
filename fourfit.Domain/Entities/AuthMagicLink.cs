using fourfit.Domain.Entities.Account;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities
{
    public class AuthMagicLink
    {
        public long Id { get; set; }
        public string UserId { get; private set; } = string.Empty;
        public Usuarios? Usuario { get; set; }
        public long? VisitanteId { get; private set; }
        public Visitante? Visitante { get; set; }
        public string EmailSnapshot { get; private set; } = string.Empty;
        public MagicLinkPurposeEnum Purpose { get; private set; }
        public string TokenHash { get; private set; } = string.Empty;
        public string RedirectPath { get; private set; } = string.Empty;
        public DateTime ExpiresAt { get; private set; }
        public DateTime? ConsumedAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string? CreatedByIp { get; private set; }
        public string? ConsumedByIp { get; private set; }
        public string? UserAgent { get; private set; }

        public void Registrar(
            string userId,
            long? visitanteId,
            string? emailSnapshot,
            MagicLinkPurposeEnum purpose,
            string tokenHash,
            string? redirectPath,
            DateTime expiresAt,
            string? createdByIp,
            string? userAgent)
        {
            UserId = userId?.Trim() ?? string.Empty;
            VisitanteId = visitanteId;
            EmailSnapshot = emailSnapshot?.Trim() ?? string.Empty;
            Purpose = purpose;
            TokenHash = tokenHash.Trim();
            RedirectPath = string.IsNullOrWhiteSpace(redirectPath) ? "/AreaVisitante" : redirectPath.Trim();
            ExpiresAt = expiresAt;
            CreatedAt = DateTime.UtcNow;
            CreatedByIp = string.IsNullOrWhiteSpace(createdByIp) ? null : createdByIp.Trim();
            UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent.Trim();
            ConsumedAt = null;
            ConsumedByIp = null;
            RevokedAt = null;
        }

        public bool IsAvailable(DateTime utcNow)
        {
            return !string.IsNullOrWhiteSpace(UserId) &&
                !ConsumedAt.HasValue &&
                !RevokedAt.HasValue &&
                ExpiresAt > utcNow;
        }

        public void Consumir(string? consumedByIp)
        {
            if (ConsumedAt.HasValue)
                return;

            ConsumedAt = DateTime.UtcNow;
            ConsumedByIp = string.IsNullOrWhiteSpace(consumedByIp) ? null : consumedByIp.Trim();
        }

        public void Revogar()
        {
            if (RevokedAt.HasValue)
                return;

            RevokedAt = DateTime.UtcNow;
        }
    }
}
