using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IVisitanteLinkPublicoRepository : IBaseRepository<VisitanteLinkPublico>
    {
        Task<VisitanteLinkPublico?> BuscarAtivoAsync(int empresaId, int estabelecimentoId);
        Task<VisitanteLinkPublico?> BuscarPorTokenAsync(string token);
        Task<VisitanteLinkPublico?> BuscarPorIdAsync(long id);
    }
}
