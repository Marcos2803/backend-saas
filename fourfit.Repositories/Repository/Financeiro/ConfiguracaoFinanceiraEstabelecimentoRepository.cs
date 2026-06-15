using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Intefaces.Financeiro;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Financeiro
{
    public class ConfiguracaoFinanceiraEstabelecimentoRepository
        : BaseRepository<ConfiguracaoFinanceiraEstabelecimento>, IConfiguracaoFinanceiraEstabelecimentoRepository
    {
        private readonly DataContexto _dataContexto;

        public ConfiguracaoFinanceiraEstabelecimentoRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<ConfiguracaoFinanceiraEstabelecimento?> BuscarPorEstabelecimentoAsync(long estabelecimentoId)
        {
            return await _dataContexto.Set<ConfiguracaoFinanceiraEstabelecimento>()
                .FirstOrDefaultAsync(x => x.EstabelecimentoId == estabelecimentoId);
        }
    }
}
