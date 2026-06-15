using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IClientesSistemaRepository:IBaseRepository<ClientesSistema>
    {
        Task<IEnumerable<ClientesSistema>> GetAll();
        Task<IEnumerable<ClientesSistema>> BuscarPorFiltros();
        Task<ClientesSistema?> BuscarPorEmpresaAsync(string? cnpj, string? email);
    }
}
