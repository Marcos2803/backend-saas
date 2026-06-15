using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Intefaces.Financeiro;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Financeiro
{
    public class RecebimentoRepository : BaseRepository<Recebimento>, IRecebimentoRepository
    {
        private readonly DataContexto _dataContexto;

        public RecebimentoRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<Recebimento?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<Recebimento>()
                .Include(x => x.ContaReceber)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Recebimento>> BuscarPorContaAsync(long contaReceberId)
        {
            return await _dataContexto.Set<Recebimento>()
                .AsNoTracking()
                .Where(x => x.ContaReceberId == contaReceberId)
                .OrderByDescending(x => x.DataRecebimento)
                .ToListAsync();
        }

        public async Task<IEnumerable<Recebimento>> BuscarPorContasAsync(IEnumerable<long> contaReceberIds)
        {
            var ids = contaReceberIds
                .Distinct()
                .ToArray();

            if (ids.Length == 0)
            {
                return Array.Empty<Recebimento>();
            }

            return await _dataContexto.Set<Recebimento>()
                .Include(x => x.ContaReceber)
                .AsNoTracking()
                .Where(x => ids.Contains(x.ContaReceberId))
                .OrderByDescending(x => x.DataRecebimento)
                .ToListAsync();
        }

        public async Task<IEnumerable<Recebimento>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim)
        {
            return await _dataContexto.Set<Recebimento>()
                .Include(x => x.ContaReceber)
                .AsNoTracking()
                .Where(x => x.ContaReceber != null &&
                            x.ContaReceber.EstabelecimentoId == estabelecimentoId &&
                            x.DataRecebimento >= inicio &&
                            x.DataRecebimento <= fim)
                .OrderByDescending(x => x.DataRecebimento)
                .ToListAsync();
        }
    }
}
