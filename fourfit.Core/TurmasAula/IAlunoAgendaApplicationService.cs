using fourfit.Core.TurmasAula.Contracts;

namespace fourfit.Core.TurmasAula
{
    public interface IAlunoAgendaApplicationService
    {
        Task<IReadOnlyCollection<AlunoAgendaItemDto>> ListarAsync(
            DateTime? dataAula,
            CancellationToken cancellationToken = default);
    }
}
