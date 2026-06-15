namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class CheckinElegibilidadeResultadoDto
    {
        public bool PermiteRegistrar { get; init; }
        public int HttpStatusCode { get; init; } = 200;
        public string? Codigo { get; init; }
        public string Mensagem { get; init; } = string.Empty;
        public string StatusCheckinSugerido { get; init; } = "Liberado";
        public string OrigemSugerida { get; init; } = "Manual";
        public IReadOnlyCollection<AlunoMotivoBloqueioDto> Motivos { get; init; } =
            Array.Empty<AlunoMotivoBloqueioDto>();
        public AlunoElegibilidadeOperacionalDto? ElegibilidadeOperacional { get; init; }
        public long? ReservaAulaIdResolvida { get; init; }
        public bool AtualizarReservaParaPresente { get; init; }
    }
}
