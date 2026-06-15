using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class FeedInstitucionalRepository : BaseRepository<FeedInstitucionalItem>, IFeedInstitucionalRepository
    {
        private readonly DataContexto _dataContexto;

        public FeedInstitucionalRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<FeedInstitucionalItem>> BuscarAtivosPorContextoAsync(
            int empresaId,
            int estabelecimentoId,
            int limit = 20)
        {
            var take = limit <= 0 ? 20 : Math.Min(limit, 50);

            return await _dataContexto.Set<FeedInstitucionalItem>()
                .Include(x => x.Estabelecimento)
                .Where(x =>
                    x.Ativo &&
                    x.EmpresaId == empresaId &&
                    x.EstabelecimentoId == estabelecimentoId)
                .OrderByDescending(x => x.DataPublicacao)
                .Take(take)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<FeedInstitucionalItem>> BuscarAtivosPorContextoEAutorAsync(
            int empresaId,
            int estabelecimentoId,
            string autorNome,
            int limit = 20)
        {
            var take = limit <= 0 ? 20 : Math.Min(limit, 50);
            var normalizedAuthor = autorNome.Trim();

            return await _dataContexto.Set<FeedInstitucionalItem>()
                .Include(x => x.Estabelecimento)
                .Where(x =>
                    x.Ativo &&
                    x.EmpresaId == empresaId &&
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.AutorNome == normalizedAuthor)
                .OrderByDescending(x => x.DataPublicacao)
                .Take(take)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<FeedInstitucionalItem?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<FeedInstitucionalItem>()
                .Include(x => x.Estabelecimento)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
