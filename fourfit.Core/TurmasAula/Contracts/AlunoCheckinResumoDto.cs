namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoCheckinResumoDto
    {
        public long Id { get; init; }
        public long ClienteAcademiaId { get; init; }
        public int EstabelecimentoId { get; init; }
        public long? TurmaAulaId { get; init; }
        public string? TurmaTitulo { get; init; }
        public string? ModalidadeDescricao { get; init; }
        public long? ReservaAulaId { get; init; }
        public DateTime DataHoraCheckin { get; init; }
        public string Status { get; init; } = string.Empty;
        public string Origem { get; init; } = string.Empty;
        public string? Observacao { get; init; }
    }
}
