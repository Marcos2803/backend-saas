using fourfit.Core.Auth.Operational;

namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoElegibilidadeContextoAvaliacaoDto
    {
        public long ClienteAcademiaId { get; init; }
        public required OperationalContextSnapshotDto OperationalContext { get; init; }
        public AlunoOperacaoTipo Operacao { get; init; }
        public long? TurmaAulaId { get; init; }
        public DateTime? DataReferencia { get; init; }
        public bool? PermiteCheckinModalidade { get; init; }
    }
}
