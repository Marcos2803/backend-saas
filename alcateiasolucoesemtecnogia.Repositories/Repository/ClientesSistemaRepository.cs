using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class ClientesSistemaRepository : BaseRepository<ClientesSistema>, IClientesSistemaRepository
    {
        public ClientesSistemaRepository(DataContexto dataContexto) : base(dataContexto)
        {
        }
    }
}
