
using fourfit.Domain.Entities.Account;
using System.Security.Claims;

namespace fourfit.Domain.Jwt
{
    public interface IGenerateJwtTokenrRepository
    {
        Task<string> CreateTokenAsync(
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
            CancellationToken cancellationToken = default);
    }
}
