using fourfit.Domain.Entities;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IVisitantesRepository : IBaseRepository<Visitante>
    {
        Task<IEnumerable<Visitante>> BuscarTodosAsync(
            int empresaId,
            int estabelecimentoId,
            string? search = null,
            VisitanteStatusEnum? status = null);
        Task<Visitante?> BuscarPorIdAsync(long id);
        Task<IEnumerable<Visitante>> BuscarDuplicidadesAsync(
            int empresaId,
            string telefoneNormalizado,
            string? emailNormalizado,
            string? documentoNormalizado,
            long? ignoreId = null);
    }
}
