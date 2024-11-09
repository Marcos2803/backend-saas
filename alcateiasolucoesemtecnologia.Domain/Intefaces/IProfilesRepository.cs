using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IProfilesRepository:IBaseRepository<Profiles>
    {
        Task<IEnumerable<ProfilesResultado>> ObterProfile(string UserId);
    }
}
