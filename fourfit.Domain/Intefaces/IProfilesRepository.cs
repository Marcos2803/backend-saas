

using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IProfilesRepository:IBaseRepository<Profiles>
    {
        Task<IEnumerable<Profiles>> BuscarPerfil(string email);
        Task<IEnumerable<AvatarCliente>> BuscarAvatar(string email);
        Task<string> CadastrarProfile(Profiles profile);
        Task<Profiles> BuscarPorUsuarioIdAsync(string UserId);
       
       
    }
}
