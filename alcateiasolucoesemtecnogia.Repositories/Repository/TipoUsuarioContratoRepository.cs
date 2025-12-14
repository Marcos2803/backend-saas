using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class TipoUsuarioContratoRepository : BaseRepository<TipoUsuarioContrato>, ITipoUsuarioContratoRepository
    {
        public TipoUsuarioContratoRepository(DataContexto dataContexto) : base(dataContexto)
        {
        }
    }
}
