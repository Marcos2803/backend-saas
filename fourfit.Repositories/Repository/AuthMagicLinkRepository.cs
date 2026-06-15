using fourfit.Domain.Entities;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class AuthMagicLinkRepository : BaseRepository<AuthMagicLink>, IAuthMagicLinkRepository
    {
        private readonly DataContexto _dataContexto;

        public AuthMagicLinkRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<AuthMagicLink?> BuscarPorTokenHashAsync(string tokenHash)
        {
            if (string.IsNullOrWhiteSpace(tokenHash))
                return null;

            return await _dataContexto.Set<AuthMagicLink>()
                .Include(x => x.Visitante)
                .Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.TokenHash == tokenHash.Trim());
        }

        public async Task<IReadOnlyCollection<AuthMagicLink>> BuscarAtivosPorUsuarioAsync(
            string userId,
            MagicLinkPurposeEnum purpose)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return Array.Empty<AuthMagicLink>();

            return await _dataContexto.Set<AuthMagicLink>()
                .Where(x =>
                    x.UserId == userId.Trim() &&
                    x.Purpose == purpose &&
                    !x.ConsumedAt.HasValue &&
                    !x.RevokedAt.HasValue &&
                    x.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();
        }
    }
}
