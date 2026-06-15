using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IModalidadesRepository : IBaseRepository<Modalidades>
    {
        Task<IEnumerable<Modalidades>> BuscarTodosAsync(string? search = null);
        Task<Modalidades?> BuscarPorIdAsync(long id);
        Task<bool> ExisteDescricaoAsync(string descricao, long? ignoreId = null);
    }
}
