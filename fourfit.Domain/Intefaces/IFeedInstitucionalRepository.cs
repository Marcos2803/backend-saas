using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IFeedInstitucionalRepository : IBaseRepository<FeedInstitucionalItem>
    {
        Task<IEnumerable<FeedInstitucionalItem>> BuscarAtivosPorContextoAsync(
            int empresaId,
            int estabelecimentoId,
            int limit = 20);

        Task<IEnumerable<FeedInstitucionalItem>> BuscarAtivosPorContextoEAutorAsync(
            int empresaId,
            int estabelecimentoId,
            string autorNome,
            int limit = 20);

        Task<FeedInstitucionalItem?> BuscarPorIdAsync(long id);
    }
}
