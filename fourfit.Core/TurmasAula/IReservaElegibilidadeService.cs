using fourfit.Core.TurmasAula.Contracts;

namespace fourfit.Core.TurmasAula
{
    public interface IReservaElegibilidadeService
    {
        Task<ReservaElegibilidadeResultadoDto> AvaliarAsync(
            ReservaElegibilidadeAvaliacaoDto request,
            CancellationToken cancellationToken = default);
    }
}
