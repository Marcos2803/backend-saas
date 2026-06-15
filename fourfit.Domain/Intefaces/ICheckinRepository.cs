using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface ICheckinRepository : IBaseRepository<Checkin>
    {
        Task<IEnumerable<Checkin>> BuscarTodosAsync(string? search = null, int? estabelecimentoId = null, DateTime? data = null);
        Task<IEnumerable<Checkin>> BuscarPorClienteAsync(long clienteAcademiaId, int estabelecimentoId, DateTime? dataInicial = null);
        Task<IReadOnlyCollection<Checkin>> BuscarRecentesPorClienteNoContextoAsync(
            long clienteAcademiaId,
            int estabelecimentoId,
            int limit = 10);
        Task<Checkin?> BuscarPorIdAsync(long id);
        Task<Checkin?> BuscarCheckinLiberadoPorTurmaEClienteNoDiaAsync(long clienteAcademiaId, long turmaAulaId, DateTime dataAula);
        Task<bool> ExisteCheckinRecenteAsync(long clienteAcademiaId, int estabelecimentoId, int janelaMinutos = 5, long? ignoreCheckinId = null);
        Task<bool> ExisteCheckinDeAulaNoDiaAsync(long clienteAcademiaId, DateTime dataAula, long? ignoreTurmaAulaId = null, long? ignoreCheckinId = null);
    }
}
