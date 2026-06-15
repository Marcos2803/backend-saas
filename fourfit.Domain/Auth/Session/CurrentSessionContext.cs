namespace fourfit.Domain.Auth.Session
{
    public sealed class CurrentSessionContext
    {
        public bool IsAuthenticated { get; init; }
        public string? UserId { get; init; }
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
        public IReadOnlyCollection<CurrentOperationalAssignment> OperationalAssignments { get; init; } = Array.Empty<CurrentOperationalAssignment>();

        public bool HasRole(string role)
        {
            return Roles.Any(currentRole =>
                string.Equals(currentRole, role, StringComparison.OrdinalIgnoreCase));
        }
    }
}
