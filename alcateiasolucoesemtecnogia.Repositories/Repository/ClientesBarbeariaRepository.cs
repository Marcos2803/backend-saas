using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class ClientesBarbeariaRepository : BaseRepository<ClientesBarbearia>, IClientesBarbeariaRepository
    {
        public ClientesBarbeariaRepository(DataContexto dataContexto) : base(dataContexto)
        {
        }
    }
}
