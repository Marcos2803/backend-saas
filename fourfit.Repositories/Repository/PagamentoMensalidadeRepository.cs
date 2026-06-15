using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class PagamentoMensalidadeRepository : BaseRepository<PagamentoMensalidade>, IPagamentoMensalidadeRepository
    {
        private readonly DataContexto _dataContexto;

        public PagamentoMensalidadeRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<PagamentoMensalidade?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<PagamentoMensalidade>()
                .Include(x => x.MensalidadeContrato)
                    .ThenInclude(x => x.ContratoAluno)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PagamentoMensalidade?> BuscarPorRecebimentoIdAsync(long recebimentoId)
        {
            return await _dataContexto.Set<PagamentoMensalidade>()
                .Include(x => x.MensalidadeContrato)
                    .ThenInclude(x => x.ContratoAluno)
                .FirstOrDefaultAsync(x => x.RecebimentoId == recebimentoId);
        }

        public async Task<IEnumerable<PagamentoMensalidade>> BuscarPorMensalidadeAsync(long mensalidadeContratoId)
        {
            return await _dataContexto.Set<PagamentoMensalidade>()
                .Include(x => x.MensalidadeContrato)
                    .ThenInclude(x => x.ContratoAluno)
                .Where(x => x.MensalidadeContratoId == mensalidadeContratoId)
                .OrderByDescending(x => x.DataPagamento)
                .ToListAsync();
        }

        public async Task<IEnumerable<PagamentoMensalidade>> BuscarPorMensalidadesAsync(IEnumerable<long> mensalidadeContratoIds)
        {
            var ids = mensalidadeContratoIds
                .Distinct()
                .ToArray();

            if (ids.Length == 0)
            {
                return Array.Empty<PagamentoMensalidade>();
            }

            return await _dataContexto.Set<PagamentoMensalidade>()
                .Include(x => x.MensalidadeContrato)
                    .ThenInclude(x => x.ContratoAluno)
                .AsNoTracking()
                .Where(x => ids.Contains(x.MensalidadeContratoId))
                .OrderByDescending(x => x.DataPagamento)
                .ToListAsync();
        }

        public async Task<IEnumerable<PagamentoMensalidade>> BuscarPorRecebimentosIdsAsync(IEnumerable<long> recebimentoIds)
        {
            var ids = recebimentoIds
                .Distinct()
                .ToArray();

            if (ids.Length == 0)
            {
                return Array.Empty<PagamentoMensalidade>();
            }

            return await _dataContexto.Set<PagamentoMensalidade>()
                .Include(x => x.MensalidadeContrato)
                    .ThenInclude(x => x.ContratoAluno)
                .AsNoTracking()
                .Where(x => x.RecebimentoId.HasValue && ids.Contains(x.RecebimentoId.Value))
                .OrderByDescending(x => x.DataPagamento)
                .ToListAsync();
        }

        public async Task<IEnumerable<PagamentoMensalidade>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim)
        {
            return await _dataContexto.Set<PagamentoMensalidade>()
                .Include(x => x.MensalidadeContrato)
                    .ThenInclude(x => x.ContratoAluno)
                .AsNoTracking()
                .Where(x =>
                    x.MensalidadeContrato.EstabelecimentoId == estabelecimentoId &&
                    x.DataPagamento >= inicio &&
                    x.DataPagamento <= fim)
                .OrderByDescending(x => x.DataPagamento)
                .ToListAsync();
        }
    }
}
