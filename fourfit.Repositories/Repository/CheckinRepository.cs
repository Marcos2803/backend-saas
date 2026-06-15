using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class CheckinRepository : BaseRepository<Checkin>, ICheckinRepository
    {
        private readonly DataContexto _dataContexto;

        public CheckinRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Checkin>> BuscarTodosAsync(string? search = null, int? estabelecimentoId = null, DateTime? data = null)
        {
            var query = _dataContexto.Set<Checkin>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Estabelecimento)
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Modalidade)
                .Include(x => x.ReservaAula)
                .AsQueryable();

            if (estabelecimentoId.HasValue && estabelecimentoId.Value > 0)
            {
                query = query.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);
            }

            if (data.HasValue)
            {
                var dataFiltro = data.Value.Date;
                query = query.Where(x => x.DataHoraCheckin.Date == dataFiltro);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var termo = search.Trim().ToUpper();
                query = query.Where(x =>
                    (x.ClienteAcademia != null && x.ClienteAcademia.NomeCliente != null && x.ClienteAcademia.NomeCliente.ToUpper().Contains(termo)) ||
                    (x.Status != null && x.Status.ToUpper().Contains(termo)) ||
                    (x.Origem != null && x.Origem.ToUpper().Contains(termo)));
            }

            return await query
                .OrderByDescending(x => x.DataHoraCheckin)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Checkin>> BuscarPorClienteAsync(
            long clienteAcademiaId,
            int estabelecimentoId,
            DateTime? dataInicial = null)
        {
            var query = _dataContexto.Set<Checkin>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Estabelecimento)
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Modalidade)
                .Include(x => x.ReservaAula)
                .Where(x =>
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    x.EstabelecimentoId == estabelecimentoId);

            if (dataInicial.HasValue)
            {
                var data = dataInicial.Value.Date;
                query = query.Where(x => x.DataHoraCheckin.Date >= data);
            }

            return await query
                .OrderByDescending(x => x.DataHoraCheckin)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IReadOnlyCollection<Checkin>> BuscarRecentesPorClienteNoContextoAsync(
            long clienteAcademiaId,
            int estabelecimentoId,
            int limit = 10)
        {
            var take = limit <= 0 ? 10 : Math.Min(limit, 20);

            return await _dataContexto.Set<Checkin>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Estabelecimento)
                .Include(x => x.TurmaAula)
                    .ThenInclude(x => x!.Modalidade)
                .Include(x => x.ReservaAula)
                .Where(x =>
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    x.EstabelecimentoId == estabelecimentoId)
                .OrderByDescending(x => x.DataHoraCheckin)
                .Take(take)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Checkin?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<Checkin>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Estabelecimento)
                .Include(x => x.TurmaAula)
                .Include(x => x.ReservaAula)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Checkin?> BuscarCheckinLiberadoPorTurmaEClienteNoDiaAsync(
            long clienteAcademiaId,
            long turmaAulaId,
            DateTime dataAula)
        {
            var data = dataAula.Date;

            return await _dataContexto.Set<Checkin>()
                .Include(x => x.ReservaAula)
                .FirstOrDefaultAsync(x =>
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    x.TurmaAulaId == turmaAulaId &&
                    x.Status == "Liberado" &&
                    x.DataHoraCheckin.Date == data);
        }

        public async Task<bool> ExisteCheckinRecenteAsync(
            long clienteAcademiaId,
            int estabelecimentoId,
            int janelaMinutos = 5,
            long? ignoreCheckinId = null)
        {
            var limite = DateTime.Now.AddMinutes(-janelaMinutos);

            var query = _dataContexto.Set<Checkin>().Where(x =>
                x.ClienteAcademiaId == clienteAcademiaId &&
                x.EstabelecimentoId == estabelecimentoId &&
                x.DataHoraCheckin >= limite);

            if (ignoreCheckinId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreCheckinId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> ExisteCheckinDeAulaNoDiaAsync(
            long clienteAcademiaId,
            DateTime dataAula,
            long? ignoreTurmaAulaId = null,
            long? ignoreCheckinId = null)
        {
            var data = dataAula.Date;

            var query = _dataContexto.Set<Checkin>()
                .Where(x =>
                    x.ClienteAcademiaId == clienteAcademiaId &&
                    x.TurmaAulaId != null &&
                    x.Status == "Liberado" &&
                    x.DataHoraCheckin.Date == data);

            if (ignoreTurmaAulaId.HasValue)
            {
                query = query.Where(x => x.TurmaAulaId != ignoreTurmaAulaId.Value);
            }

            if (ignoreCheckinId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreCheckinId.Value);
            }

            return await query.AnyAsync();
        }
    }
}
