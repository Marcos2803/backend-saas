using fourfit.Core.Auth.Contracts;

namespace fourfit.Core.Auth.Membership
{
    public interface IMembershipContextService
    {
        Task<MembershipSnapshotDto> BuildAsync(string userId, CancellationToken cancellationToken = default);
        Task<MembershipSnapshotDto> BuildAsync(
            string userId,
            MembershipContextPreferenceDto? preferredContext,
            CancellationToken cancellationToken = default);
        Task<int?> BuscarEmpresaDoEstabelecimentoAsync(int estabelecimentoId, CancellationToken cancellationToken = default);
    }
}
