using fourfit.Core.Auth.Operational;

namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class CheckinElegibilidadeAvaliacaoDto
    {
        public long ClienteAcademiaId { get; init; }
        public long? CheckinIdIgnorado { get; init; }
        public long? TurmaAulaId { get; init; }
        public long? ReservaAulaId { get; init; }
        public string? Origem { get; init; }
        public required OperationalContextSnapshotDto OperationalContext { get; init; }
    }
}
