
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;

namespace fourfit.Repositories.Repository
{
    public class TipoUsuarioContratoRepository : BaseRepository<TipoUsuarioContrato>, ITipoUsuarioContratoRepository
    {
        public TipoUsuarioContratoRepository(DataContexto dataContexto) : base(dataContexto)
        {
        }
    }
}
