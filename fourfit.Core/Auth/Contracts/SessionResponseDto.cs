namespace fourfit.Core.Auth.Contracts
{
    public sealed class SessionResponseDto
    {
        public string UserId { get; init; } = string.Empty;
        public string? Email { get; init; }
        public string? UserName { get; init; }
        public string? FullName { get; init; }
        public IReadOnlyCollection<string> Roles { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> EmpresaIds { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> EstabelecimentoIds { get; init; } = Array.Empty<string>();
        public string? ActiveEmpresaId { get; init; }
        public string? ActiveEstabelecimentoId { get; init; }
        public string? ActiveProfile { get; init; }
        public string? ActiveCargoId { get; init; }
        public string? ActiveCargoNome { get; init; }
        public IReadOnlyCollection<string> Scopes { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<OperationalAssignmentDto> OperationalAssignments { get; init; } = Array.Empty<OperationalAssignmentDto>();
    }
}
