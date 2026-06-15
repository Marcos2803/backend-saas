using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Intefaces.Financeiro;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Financeiro
{
    public class MovimentoCaixaRepository : BaseRepository<MovimentoCaixa>, IMovimentoCaixaRepository
    {
        private readonly DataContexto _dataContexto;

        public MovimentoCaixaRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<MovimentoCaixa>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim)
        {
            return await _dataContexto.Set<MovimentoCaixa>()
                .AsNoTracking()
                .Where(x => x.EstabelecimentoId == estabelecimentoId &&
                            x.DataMovimento >= inicio &&
                            x.DataMovimento <= fim)
                .OrderByDescending(x => x.DataMovimento)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovimentoCaixa>> BuscarPorContaReceberOuRecebimentosAsync(long contaReceberId, IEnumerable<long> recebimentoIds)
        {
            var ids = recebimentoIds
                .Distinct()
                .ToArray();

            return await _dataContexto.Set<MovimentoCaixa>()
                .AsNoTracking()
                .Where(x =>
                    x.ContaReceberId == contaReceberId ||
                    (x.RecebimentoId.HasValue && ids.Contains(x.RecebimentoId.Value)))
                .OrderByDescending(x => x.DataMovimento)
                .ToListAsync();
        }
    }
}
