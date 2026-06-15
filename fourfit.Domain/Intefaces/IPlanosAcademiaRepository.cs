using fourfit.Domain.Entities.Generics;

namespace fourfit.Domain.Intefaces
{
    public interface IPlanosAcademiaRepository
    {
        Task<IEnumerable<PlanosAcademia>> BuscarTodosAsync(string? search = null);
        Task<PlanosAcademia?> BuscarPorIdAsync(long id);
        Task<bool> ExisteNomeAsync(string nome, long? ignoreId = null);
        Task<bool> PossuiVinculosAsync(long id);
    }
}
