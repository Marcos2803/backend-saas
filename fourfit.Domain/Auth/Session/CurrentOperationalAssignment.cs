namespace fourfit.Domain.Auth.Session
{
    public sealed class CurrentOperationalAssignment
    {
        public int EmpresaId { get; init; }
        public int EstabelecimentoId { get; init; }
        public int? CargoId { get; init; }
        public string? CargoNome { get; init; }
        public IReadOnlyCollection<string> Scopes { get; init; } = Array.Empty<string>();
        public string Source { get; init; } = string.Empty;
    }
}
