using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IReservaAulaRepository : IBaseRepository<ReservaAula>
    {
        Task<IEnumerable<ReservaAula>> BuscarPorTurmaAsync(long turmaAulaId);
        Task<IEnumerable<ReservaAula>> BuscarPorClienteAsync(long clienteAcademiaId);
        Task<IReadOnlyCollection<ReservaAula>> BuscarRecentesPorClienteNoContextoAsync(
            long clienteAcademiaId,
            int estabelecimentoId,
            int limit = 10);
        Task<ReservaAula?> BuscarPorIdAsync(long id);
        Task<bool> ExisteReservaAtivaAsync(long turmaAulaId, long clienteAcademiaId, long? ignoreId = null);
        Task<bool> ExisteReservaAtivaNoDiaAsync(long clienteAcademiaId, DateTime dataAula, long? ignoreTurmaAulaId = null);
        Task<int> ContarReservasOcupandoVagaAsync(long turmaAulaId);
        Task<int> ContarReservasOcupandoVagaNaSemanaAsync(
            long clienteAcademiaId,
            DateTime inicioSemana,
            DateTime fimSemana,
            long? ignoreTurmaAulaId = null);
        Task<ReservaAula?> BuscarPrimeiraListaEsperaAsync(long turmaAulaId);
        Task<ReservaAula?> BuscarReservaAtivaPorTurmaEClienteAsync(long turmaAulaId, long clienteAcademiaId);
    }
}
