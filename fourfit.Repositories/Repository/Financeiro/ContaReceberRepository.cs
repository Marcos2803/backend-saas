using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Intefaces.Financeiro;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Financeiro
{
    public class ContaReceberRepository : BaseRepository<ContaReceber>, IContaReceberRepository
    {
        private readonly DataContexto _dataContexto;

        public ContaReceberRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<ContaReceber?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<ContaReceber>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.PlanoAluno)
                .Include(x => x.Recebimentos)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<ContaReceber>> BuscarPorIdsAsync(IEnumerable<long> ids)
        {
            var contaIds = ids
                .Distinct()
                .ToArray();

            if (contaIds.Length == 0)
            {
                return Array.Empty<ContaReceber>();
            }

            return await _dataContexto.Set<ContaReceber>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.PlanoAluno)
                .AsNoTracking()
                .Where(x => contaIds.Contains(x.Id))
                .ToListAsync();
        }

        public async Task<IEnumerable<ContaReceber>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim)
        {
            return await _dataContexto.Set<ContaReceber>()
                .Include(x => x.ClienteAcademia)
                .AsNoTracking()
                .Where(x => x.EstabelecimentoId == estabelecimentoId &&
                            x.DataCompetencia >= inicio &&
                            x.DataCompetencia <= fim)
                .OrderByDescending(x => x.DataCompetencia)
                .ToListAsync();
        }

        public async Task<IEnumerable<ContaReceber>> BuscarEmAbertoAsync(long estabelecimentoId)
        {
            return await _dataContexto.Set<ContaReceber>()
                .Include(x => x.ClienteAcademia)
                .AsNoTracking()
                .Where(x => x.EstabelecimentoId == estabelecimentoId &&
                            x.ValorAberto > 0 &&
                            x.StatusContaReceber != Domain.Enumerables.StatusContaReceberEnum.Cancelada &&
                            x.StatusContaReceber != Domain.Enumerables.StatusContaReceberEnum.Estornada)
                .OrderBy(x => x.DataVencimento)
                .ToListAsync();
        }
    }
}
