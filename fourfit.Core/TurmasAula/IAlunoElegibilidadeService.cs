using fourfit.Core.Auth.Operational;
using fourfit.Core.TurmasAula.Contracts;

namespace fourfit.Core.TurmasAula
{
    public interface IAlunoElegibilidadeService
    {
        Task<AlunoElegibilidadeOperacionalDto> AvaliarAsync(
            long clienteAcademiaId,
            OperationalContextSnapshotDto operationalContext,
            AlunoOperacaoTipo operacao,
            CancellationToken cancellationToken = default);

        Task<AlunoElegibilidadeOperacionalDto> AvaliarAsync(
            AlunoElegibilidadeContextoAvaliacaoDto request,
            CancellationToken cancellationToken = default);
    }
}
