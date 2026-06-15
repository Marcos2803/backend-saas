namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoMotivoBloqueioDto
    {
        public MotivoBloqueioOperacional Motivo { get; init; }
        public string Codigo { get; init; } = string.Empty;
        public string Mensagem { get; init; } = string.Empty;
        public bool Bloqueante { get; init; } = true;
    }
}
