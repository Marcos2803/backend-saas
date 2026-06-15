namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoAgendaItemDto
    {
        public long Id { get; init; }
        public int EstabelecimentoId { get; init; }
        public string EstabelecimentoNomeFantasia { get; init; } = string.Empty;
        public long ModalidadeId { get; init; }
        public string ModalidadeDescricao { get; init; } = string.Empty;
        public int FuncionarioId { get; init; }
        public string CoachNome { get; init; } = string.Empty;
        public string Titulo { get; init; } = string.Empty;
        public string? Descricao { get; init; }
        public DateTime DataAula { get; init; }
        public TimeSpan HoraInicio { get; init; }
        public TimeSpan HoraFim { get; init; }
        public int CapacidadeMaxima { get; init; }
        public bool PermiteListaEspera { get; init; }
        public bool Ativa { get; init; }
    }
}
