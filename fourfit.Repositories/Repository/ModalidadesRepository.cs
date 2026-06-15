using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class ModalidadesRepository : BaseRepository<Modalidades>, IModalidadesRepository
    {
        private readonly DataContexto _dataContexto;

        public ModalidadesRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Modalidades>> BuscarTodosAsync(string? search = null)
        {
            var query = _dataContexto.Set<Modalidades>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var termo = search.Trim().ToUpper();
                query = query.Where(x =>
                    x.Descricao != null &&
                    x.Descricao.ToUpper().Contains(termo));
            }

            return await query
                .OrderBy(x => x.Descricao)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Modalidades?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<Modalidades>()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExisteDescricaoAsync(string descricao, long? ignoreId = null)
        {
            var descricaoNormalizada = descricao.Trim().ToUpper();

            return await _dataContexto.Set<Modalidades>().AnyAsync(x =>
                x.Descricao != null
                && x.Descricao.ToUpper() == descricaoNormalizada
                && (!ignoreId.HasValue || x.Id != ignoreId.Value));
        }
    }
}
