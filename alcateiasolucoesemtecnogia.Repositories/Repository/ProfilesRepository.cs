using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    class ProfilesRepository : BaseRepository<Profiles>, IProfilesRepository
    {
        private readonly DataContexto _dataContexto;

        public ProfilesRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<ProfilesResultado>> ObterProfile(string UserId)
        {
            var perfil = await _dataContexto.Set<ProfilesResultado>().FindAsync(UserId);
            if (perfil != null)
            {
                return (IEnumerable<ProfilesResultado>)perfil;
            }
            else
            {
                return null;
            }
           
        }
    }
}
