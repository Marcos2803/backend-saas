using fourfit.Domain.Entities;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IAuthMagicLinkRepository : IBaseRepository<AuthMagicLink>
    {
        Task<AuthMagicLink?> BuscarPorTokenHashAsync(string tokenHash);
        Task<IReadOnlyCollection<AuthMagicLink>> BuscarAtivosPorUsuarioAsync(
            string userId,
            MagicLinkPurposeEnum purpose);
    }
}
