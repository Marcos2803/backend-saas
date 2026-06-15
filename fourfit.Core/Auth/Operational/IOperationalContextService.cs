using fourfit.Core.Auth.Contracts;

namespace fourfit.Core.Auth.Operational
{
    public interface IOperationalContextService
    {
        Task<OperationalContextSnapshotDto> RequireActiveAsync(
            int? empresaId = null,
            int? estabelecimentoId = null,
            CancellationToken cancellationToken = default);

        Task<OperationalContextSnapshotDto> RequireScopeAsync(
            string requiredScope,
            int? empresaId = null,
            int? estabelecimentoId = null,
            CancellationToken cancellationToken = default);
    }
}
