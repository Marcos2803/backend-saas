using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IClientesSistemaRepository:IBaseRepository<ClientesSistema>
    {
        Task<IEnumerable<ClientesSistema>> GetAll();
        Task<IEnumerable<ClientesSistema>> BuscarPorFiltros();
    }
}
