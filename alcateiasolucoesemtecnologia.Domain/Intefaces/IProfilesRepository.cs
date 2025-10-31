using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IProfilesRepository:IBaseRepository<Profiles>
    {
        Task<IEnumerable<Profiles>> BuscarPerfil(string email);
        Task<IEnumerable<AvatarCliente>> BuscarAvatar(string email);
        Task<string> CadastrarProfile(Profiles profile);
        Task<Profiles> BuscarPorUsuarioIdAsync(string UserId);
       
       
    }
}
