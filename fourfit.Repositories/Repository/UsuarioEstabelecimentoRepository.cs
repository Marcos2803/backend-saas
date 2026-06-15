using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class UsuarioEstabelecimentoRepository : BaseRepository<UsuarioEstabelecimento>, IUsuarioEstabelecimentoRepository
    {
        private readonly DataContexto _dataContexto;

        public UsuarioEstabelecimentoRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<UsuarioEstabelecimento>> BuscarAtivosPorUsuarioAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return Array.Empty<UsuarioEstabelecimento>();

            return await _dataContexto.Set<UsuarioEstabelecimento>()
                .AsNoTracking()
                .Where(x => x.UsuarioId == userId && x.Ativo)
                .ToListAsync();
        }
    }
}
