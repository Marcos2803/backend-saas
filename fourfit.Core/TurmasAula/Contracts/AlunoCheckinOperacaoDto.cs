namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoCheckinOperacaoDto
    {
        public long CheckinId { get; init; }
        public string Status { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string ClienteNome { get; init; } = string.Empty;
        public string? Observacao { get; init; }
    }
}
