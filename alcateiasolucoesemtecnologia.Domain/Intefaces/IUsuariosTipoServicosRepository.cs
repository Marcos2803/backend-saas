using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IUsuariosTipoServicosRepository:IBaseRepository<Usuarios>
    {
        Task<IEnumerable<Usuarios>> BuscarUsuarios();
        Task<IEnumerable<Usuarios>> BuscarUsuariosPorStatus(int status);

    }
}
