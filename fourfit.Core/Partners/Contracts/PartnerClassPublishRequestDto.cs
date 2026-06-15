using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Contracts
{
    public sealed class PartnerClassPublishRequestDto
    {
        public PartnerProviderType Provider { get; init; }
        public int EmpresaId { get; init; }
        public int EstabelecimentoId { get; init; }
        public long TurmaAulaId { get; init; }
        public long? GradeHorarioId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string? CoachName { get; init; }
        public string? ModalityName { get; init; }
        public DateTime DataAula { get; init; }
        public TimeSpan HoraInicio { get; init; }
        public TimeSpan HoraFim { get; init; }
        public int CapacidadeMaxima { get; init; }
        public bool PermiteListaEspera { get; init; }
        public string? Timezone { get; init; }
    }
}
