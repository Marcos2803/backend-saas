using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class EstabelecimentosRepository : BaseRepository<Estabelecimentos>, IEstabelecimentosRepository
    {
        public EstabelecimentosRepository(DataContexto dataContexto) : base(dataContexto)
        {
        }
    }
}
