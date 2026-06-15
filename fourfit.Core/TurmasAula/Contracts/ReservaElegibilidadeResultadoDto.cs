namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class ReservaElegibilidadeResultadoDto
    {
        public bool Permitido { get; init; }
        public int HttpStatusCode { get; init; } = 200;
        public string? Codigo { get; init; }
        public string Mensagem { get; init; } = string.Empty;
        public IReadOnlyCollection<AlunoMotivoBloqueioDto> Motivos { get; init; } =
            Array.Empty<AlunoMotivoBloqueioDto>();
        public AlunoElegibilidadeOperacionalDto? ElegibilidadeOperacional { get; init; }
        public string? StatusReservaSugerido { get; init; }
        public int OcupacaoAtual { get; init; }
        public int CapacidadeMaxima { get; init; }
        public bool PermiteListaEspera { get; init; }
    }
}
