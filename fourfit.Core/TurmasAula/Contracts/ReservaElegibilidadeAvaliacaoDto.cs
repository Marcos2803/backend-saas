using fourfit.Core.Auth.Operational;

namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class ReservaElegibilidadeAvaliacaoDto
    {
        public long ClienteAcademiaId { get; init; }
        public long TurmaAulaId { get; init; }
        public long? ReservaAulaIdIgnorada { get; init; }
        public required OperationalContextSnapshotDto OperationalContext { get; init; }
    }
}
