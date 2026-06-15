using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class VisitanteLinkPublicoRepository : BaseRepository<VisitanteLinkPublico>, IVisitanteLinkPublicoRepository
    {
        private readonly DataContexto _dataContexto;

        public VisitanteLinkPublicoRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<VisitanteLinkPublico?> BuscarAtivoAsync(int empresaId, int estabelecimentoId)
        {
            return await BaseQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.EmpresaId == empresaId &&
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.Ativo);
        }

        public async Task<VisitanteLinkPublico?> BuscarPorTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var normalizedToken = token.Trim();

            return await BaseQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Token == normalizedToken && x.Ativo);
        }

        public async Task<VisitanteLinkPublico?> BuscarPorIdAsync(long id)
        {
            return await BaseQuery()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        private IQueryable<VisitanteLinkPublico> BaseQuery()
        {
            return _dataContexto.Set<VisitanteLinkPublico>()
                .Include(x => x.Empresa)
                .Include(x => x.Estabelecimento)
                .Include(x => x.ResponsavelComercial);
        }
    }
}
