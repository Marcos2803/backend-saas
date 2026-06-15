using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface ICargosRepository : IBaseRepository<Cargos>
    {
        Task<IEnumerable<Cargos>> BuscarTodosAsync(string? search = null);
        Task<Cargos?> BuscarPorIdAsync(int id);
        Task<bool> ExisteCargoAsync(string cargo, int? ignoreId = null);
    }
}
