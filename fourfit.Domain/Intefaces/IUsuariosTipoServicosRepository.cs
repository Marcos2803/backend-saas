using fourfit.Domain.Entities.Account;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IUsuariosTipoServicosRepository : IBaseRepository<Usuarios>
    {
        Task<IEnumerable<Usuarios>> BuscarUsuarios();
        Task<IEnumerable<Usuarios>> BuscarUsuariosPorStatus(int status);
        Task<IEnumerable<Usuarios>> BuscarUsuariosPorNome(
            string nome,
            int? empresaId = null,
            int? estabelecimentoId = null);
    }
}
