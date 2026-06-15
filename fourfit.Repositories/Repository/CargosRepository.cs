using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class CargosRepository : BaseRepository<Cargos>, ICargosRepository
    {
        private readonly DataContexto _dataContexto;

        public CargosRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Cargos>> BuscarTodosAsync(string? search = null)
        {
            var query = _dataContexto.Cargos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    (x.Cargo != null && x.Cargo.Contains(search)) ||
                    (x.Descricao != null && x.Descricao.Contains(search)));
            }

            return await query
                .OrderBy(x => x.Cargo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Cargos?> BuscarPorIdAsync(int id)
        {
            return await _dataContexto.Cargos.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExisteCargoAsync(string cargo, int? ignoreId = null)
        {
            var normalizedCargo = cargo.Trim().ToUpper();
            return await _dataContexto.Cargos.AnyAsync(x =>
                x.Cargo != null
                && x.Cargo.ToUpper() == normalizedCargo
                && (!ignoreId.HasValue || x.Id != ignoreId.Value));
        }
    }
}
