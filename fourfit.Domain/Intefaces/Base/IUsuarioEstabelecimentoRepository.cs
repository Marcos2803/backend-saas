using fourfit.Domain.Entities;

namespace fourfit.Domain.Intefaces.Base
{
    public interface IUsuarioEstabelecimentoRepository : IBaseRepository<UsuarioEstabelecimento>
    {
        Task<IEnumerable<UsuarioEstabelecimento>> BuscarAtivosPorUsuarioAsync(string userId);
    }
}
