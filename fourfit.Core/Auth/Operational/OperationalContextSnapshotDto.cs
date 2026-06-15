using fourfit.Core.Auth.Contracts;
using fourfit.Domain.Auth.Session;

namespace fourfit.Core.Auth.Operational
{
    public sealed class OperationalContextSnapshotDto
    {
        public CurrentSessionContext Session { get; init; } = new();
        public MembershipSnapshotDto Membership { get; init; } = new();
        public OperationalAssignmentDto ActiveAssignment { get; init; } = new();
        public int ActiveEmpresaId { get; init; }
        public int ActiveEstabelecimentoId { get; init; }
        public string? ActiveProfile { get; init; }
        public int? ActiveCargoId { get; init; }
        public string? ActiveCargoNome { get; init; }
        public IReadOnlyCollection<string> Scopes { get; init; } = Array.Empty<string>();
    }
}
