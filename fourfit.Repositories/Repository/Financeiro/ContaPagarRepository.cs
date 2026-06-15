using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Intefaces.Financeiro;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Financeiro
{
    public class ContaPagarRepository : BaseRepository<ContaPagar>, IContaPagarRepository
    {
        private readonly DataContexto _dataContexto;

        public ContaPagarRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<ContaPagar?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<ContaPagar>()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<ContaPagar>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim)
        {
            return await _dataContexto.Set<ContaPagar>()
                .AsNoTracking()
                .Where(x => x.EstabelecimentoId == estabelecimentoId &&
                            x.DataCompetencia >= inicio &&
                            x.DataCompetencia <= fim)
                .OrderByDescending(x => x.DataCompetencia)
                .ToListAsync();
        }
    }
}
