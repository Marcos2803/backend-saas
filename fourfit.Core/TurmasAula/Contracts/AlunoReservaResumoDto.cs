namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoReservaResumoDto
    {
        public long Id { get; init; }
        public long TurmaAulaId { get; init; }
        public string TurmaTitulo { get; init; } = string.Empty;
        public DateTime DataAula { get; init; }
        public string HoraInicio { get; init; } = string.Empty;
        public string HoraFim { get; init; } = string.Empty;
        public string EstabelecimentoNomeFantasia { get; init; } = string.Empty;
        public string ModalidadeDescricao { get; init; } = string.Empty;
        public string CoachNome { get; init; } = string.Empty;
        public long ClienteAcademiaId { get; init; }
        public string Status { get; init; } = string.Empty;
        public DateTime DataReserva { get; init; }
        public string? Observacao { get; init; }
    }
}
