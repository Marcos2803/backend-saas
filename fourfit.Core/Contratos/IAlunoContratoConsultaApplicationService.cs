using fourfit.Core.Contratos.Contracts;

namespace fourfit.Core.Contratos
{
    public interface IAlunoContratoConsultaApplicationService
    {
        Task<AlunoMeuContratoDto?> ObterMeuContratoAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<AlunoMinhaMensalidadeDto>> ObterMinhasMensalidadesAsync(CancellationToken cancellationToken = default);
        Task<AlunoMinhaElegibilidadeDto> ObterMinhaElegibilidadeAsync(CancellationToken cancellationToken = default);
    }
}
