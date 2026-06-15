using fourfit.Core.Auth.Operational;
using fourfit.Core.Visitantes.Contracts;

namespace fourfit.Core.Visitantes
{
    public interface IVisitanteApplicationService
    {
        Task<IReadOnlyCollection<VisitanteDto>> ListarAsync(
            ListarVisitantesQuery query,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default);
        Task<VisitanteDto?> ObterPorIdAsync(
            long id,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default);
        Task<VisitanteDuplicidadeResultadoDto> ValidarDuplicidadeAsync(
            ValidarDuplicidadeVisitanteCommand command,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default);
        Task<VisitanteDto> CadastrarInternoAsync(
            CadastrarVisitanteCommand command,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default);
        Task<VisitanteDto> AtualizarStatusAsync(
            long id,
            AtualizarVisitanteStatusCommand command,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default);
        Task<VisitanteLinkPublicoDto?> ObterLinkPublicoAsync(
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default);
        Task<VisitanteLinkPublicoDto> ConfigurarLinkPublicoAsync(
            ConfigurarLinkPublicoVisitanteCommand command,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default);
        Task<VisitanteFormularioPublicoDto?> ObterFormularioPublicoAsync(
            string token,
            CancellationToken cancellationToken = default);
        Task<VisitanteCaptacaoPublicaDto> CadastrarPublicoAsync(
            string token,
            CadastrarVisitantePublicoCommand command,
            CancellationToken cancellationToken = default);
    }
}
