using fourfit.Core.TurmasAula.Contracts;

namespace fourfit.Core.TurmasAula
{
    public interface IAlunoOperacoesApplicationService
    {
        Task<AlunoTurmaDetalheDto> ObterDetalheTurmaAsync(
            long turmaAulaId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<AlunoReservaResumoDto>> ListarMinhasReservasAsync(
            CancellationToken cancellationToken = default);

        Task<AlunoReservaOperacaoDto> ReservarAsync(
            long turmaAulaId,
            string? observacao,
            CancellationToken cancellationToken = default);

        Task<AlunoReservaOperacaoDto> CancelarReservaAsync(
            long reservaId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<AlunoCheckinResumoDto>> ListarMeuHistoricoAsync(
            DateTime? dataInicial,
            CancellationToken cancellationToken = default);

        Task<AlunoCheckinOperacaoDto> RegistrarCheckinAsync(
            long? turmaAulaId,
            long? reservaAulaId,
            string? origem,
            string? observacao,
            CancellationToken cancellationToken = default);
    }
}
