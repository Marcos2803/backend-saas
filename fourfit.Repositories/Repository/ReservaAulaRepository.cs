using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class ReservaAulaRepository : BaseRepository<ReservaAula>, IReservaAulaRepository
    {
        private readonly DataContexto _dataContexto;
        private static readonly string[] StatusOcupandoVaga = ["Reservada", "Presente"];

        public ReservaAulaRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<ReservaAula>> BuscarPorTurmaAsync(long turmaAulaId)
        {
            return await _dataContexto.Set<ReservaAula>()
                .Include(x => x.TurmaAula)
                .Include(x => x.ClienteAcademia)
                .Where(x =>
                    x.TurmaAulaId == turmaAulaId &&
                    x.Status != "Cancelada" &&
                    x.Status != "NoShow")
                .OrderBy(x => x.Status == "ListaEspera" ? 1 : 0)
                .ThenBy(x => x.DataReserva)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<ReservaAula>> BuscarPorClienteAsync(long clienteAcademiaId)
        {
            return await _dataContexto.Set<ReservaAula>()
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Modalidade)
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Funcionario)
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Estabelecimento)
                .Where(x => x.ClienteAcademiaId == clienteAcademiaId)
                .OrderByDescending(x => x.DataReserva)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IReadOnlyCollection<ReservaAula>> BuscarRecentesPorClienteNoContextoAsync(
            long clienteAcademiaId,
            int estabelecimentoId,
            int limit = 10)
        {
            var take = limit <= 0 ? 10 : Math.Min(limit, 20);

            return await _dataContexto.Set<ReservaAula>()
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Modalidade)
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Funcionario)
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Estabelecimento)
                .Where(x =>
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    x.TurmaAula != null &&
                    x.TurmaAula.EstabelecimentoId == estabelecimentoId)
                .OrderByDescending(x => x.DataReserva)
                .Take(take)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ReservaAula?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<ReservaAula>()
                .Include(x => x.TurmaAula)
                .Include(x => x.ClienteAcademia)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExisteReservaAtivaAsync(long turmaAulaId, long clienteAcademiaId, long? ignoreId = null)
        {
            var query = _dataContexto.Set<ReservaAula>()
                .Where(x =>
                    x.TurmaAulaId == turmaAulaId &&
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    x.Status != "Cancelada" &&
                    x.Status != "NoShow");

            if (ignoreId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> ExisteReservaAtivaNoDiaAsync(
            long clienteAcademiaId,
            DateTime dataAula,
            long? ignoreTurmaAulaId = null)
        {
            var data = dataAula.Date;

            var query = _dataContexto.Set<ReservaAula>()
                .Include(x => x.TurmaAula)
                .Where(x =>
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    x.Status != "Cancelada" &&
                    x.Status != "NoShow" &&
                    x.TurmaAula != null &&
                    x.TurmaAula.DataAula == data);

            if (ignoreTurmaAulaId.HasValue)
            {
                query = query.Where(x => x.TurmaAulaId != ignoreTurmaAulaId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<int> ContarReservasOcupandoVagaAsync(long turmaAulaId)
        {
            return await _dataContexto.Set<ReservaAula>()
                .CountAsync(x =>
                    x.TurmaAulaId == turmaAulaId &&
                    StatusOcupandoVaga.Contains(x.Status!));
        }

        public async Task<int> ContarReservasOcupandoVagaNaSemanaAsync(
            long clienteAcademiaId,
            DateTime inicioSemana,
            DateTime fimSemana,
            long? ignoreTurmaAulaId = null)
        {
            var query = _dataContexto.Set<ReservaAula>()
                .Include(x => x.TurmaAula)
                .Where(x =>
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    StatusOcupandoVaga.Contains(x.Status!) &&
                    x.TurmaAula != null &&
                    x.TurmaAula.DataAula >= inicioSemana.Date &&
                    x.TurmaAula.DataAula <= fimSemana.Date);

            if (ignoreTurmaAulaId.HasValue)
            {
                query = query.Where(x => x.TurmaAulaId != ignoreTurmaAulaId.Value);
            }

            return await query.CountAsync();
        }

        public async Task<ReservaAula?> BuscarPrimeiraListaEsperaAsync(long turmaAulaId)
        {
            return await _dataContexto.Set<ReservaAula>()
                .Where(x => x.TurmaAulaId == turmaAulaId && x.Status == "ListaEspera")
                .OrderBy(x => x.DataReserva)
                .FirstOrDefaultAsync();
        }

        public async Task<ReservaAula?> BuscarReservaAtivaPorTurmaEClienteAsync(long turmaAulaId, long clienteAcademiaId)
        {
            return await _dataContexto.Set<ReservaAula>()
                .FirstOrDefaultAsync(x =>
                    x.TurmaAulaId == turmaAulaId &&
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    x.Status != "Cancelada" &&
                    x.Status != "NoShow");
        }
    }
}
