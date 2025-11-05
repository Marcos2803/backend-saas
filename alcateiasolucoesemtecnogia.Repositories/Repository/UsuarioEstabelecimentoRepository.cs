using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class UsuarioEstabelecimentoRepository : BaseRepository<UsuarioEstabelecimento>, IUsuarioEstabelecimentoRepository
    {
        public UsuarioEstabelecimentoRepository(DataContexto dataContexto) : base(dataContexto)
        {
        }
    }
}
