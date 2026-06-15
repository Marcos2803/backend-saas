using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IClientesAcademiaRepository : IBaseRepository<ClientesAcademia>
    {
        Task<IEnumerable<ClientesAcademia>> BuscarTodosAsync(
            string? search = null,
            int? empresaId = null,
            int? estabelecimentoId = null,
            bool incluirRegistrosLegadosDaEmpresa = false);
        Task<ClientesAcademia?> BuscarPorIdAsync(long id);
        Task<ClientesAcademia?> BuscarPorUserIdAsync(string userId);
        Task<IReadOnlyCollection<ClientesAcademia>> BuscarTodosPorUsuarioOuEmailAsync(string? userId, string? email);
        Task<ClientesAcademia?> BuscarPorUsuarioOuEmailNoContextoAsync(
            string? userId,
            string? email,
            int empresaId,
            int estabelecimentoId);
        Task<ClientesAcademia?> BuscarPorUsuarioOuEmailAsync(string? userId, string? email);
        Task<IEnumerable<ClientesAcademia>> BuscarDuplicidadesAsync(
            int empresaId,
            string? contatoNormalizado,
            string? emailNormalizado);
        Task<bool> ExisteClienteAcademiaAsync(
            string? email,
            string? contato,
            int empresaId,
            int estabelecimentoId,
            long? ignoreId = null);
        Task<bool> ExisteVinculoUsuarioAsync(string userId, long? ignoreId = null);
        Task<bool> PossuiAgendamentosAsync(long id);
    }
}
