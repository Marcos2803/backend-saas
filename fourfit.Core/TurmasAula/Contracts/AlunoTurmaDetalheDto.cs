namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoTurmaDetalheDto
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
        public int VagasOcupadas { get; init; }
        public int VagasDisponiveis { get; init; }
        public bool Lotada { get; init; }
        public long? MinhaReservaId { get; init; }
        public string? MinhaReservaStatus { get; init; }
        public bool ElegivelParaReserva { get; init; }
        public string? StatusReservaSugerido { get; init; }
        public string? CodigoElegibilidadeReserva { get; init; }
        public IReadOnlyCollection<string> MotivosBloqueioReserva { get; init; } = Array.Empty<string>();
        public string MensagemElegibilidadeReserva { get; init; } = string.Empty;
        public bool ElegivelParaCheckin { get; init; }
        public string? StatusCheckinSugerido { get; init; }
        public string? CodigoElegibilidadeCheckin { get; init; }
        public IReadOnlyCollection<string> MotivosBloqueioCheckin { get; init; } = Array.Empty<string>();
        public string MensagemElegibilidadeCheckin { get; init; } = string.Empty;
    }
}
