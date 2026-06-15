namespace fourfit.Core.Auth.Contracts
{
    public sealed class MembershipSnapshotDto
    {
        public string UserId { get; init; } = string.Empty;
        public string? Email { get; init; }
        public string? UserName { get; init; }
        public string? FullName { get; init; }
        public IReadOnlyCollection<string> Roles { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<int> EmpresaIds { get; init; } = Array.Empty<int>();
        public IReadOnlyCollection<int> EstabelecimentoIds { get; init; } = Array.Empty<int>();
        public int? ActiveEmpresaId { get; init; }
        public int? ActiveEstabelecimentoId { get; init; }
        public string? ActiveProfile { get; init; }
        public int? ActiveCargoId { get; init; }
        public string? ActiveCargoNome { get; init; }
        public IReadOnlyCollection<string> Scopes { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<OperationalAssignmentDto> OperationalAssignments { get; init; } = Array.Empty<OperationalAssignmentDto>();
    }
}
