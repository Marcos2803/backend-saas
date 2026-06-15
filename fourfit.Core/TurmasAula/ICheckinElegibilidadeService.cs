using fourfit.Core.TurmasAula.Contracts;

namespace fourfit.Core.TurmasAula
{
    public interface ICheckinElegibilidadeService
    {
        Task<CheckinElegibilidadeResultadoDto> AvaliarAsync(
            CheckinElegibilidadeAvaliacaoDto request,
            CancellationToken cancellationToken = default);
    }
}
