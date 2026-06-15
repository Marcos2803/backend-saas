namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoReservaOperacaoDto
    {
        public long ReservaId { get; init; }
        public string Status { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
    }
}
